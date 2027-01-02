#include <iostream>
#include <string>
#include <pqxx/pqxx> //postgre library
#include <httplib.h>
#include <nlohmann/json.hpp>
#include <openssl/rand.h>
#include <openssl/sha.h>
#pragma warning(disable : 4996)



class Database {
public:
	bool login(const std::string& username, const std::string& password, int& user_id) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::read_transaction tx(conn);
			pqxx::result rows = tx.exec_params(
				"SELECT id, username FROM users WHERE username = $1 AND password_hash = $2",
				username, password);
			if (!rows.empty()) {
				user_id = rows[0]["id"].as<int>();
				std::cout << "User found: " << rows[0]["username"].c_str() << std::endl;
				return true;
			}
			else {
				std::cout << "User not found or incorrect password." << std::endl;
				return false;

			}
			  
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	}

	bool register_user(const std::string& username, const std::string& password) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::work tx(conn);
			tx.exec_params(
				"INSERT INTO users (username, password) VALUES ($1, $2)",
				username, password);
			tx.commit();
			std::cout << "User registered: " << username << std::endl;
			return true;
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	}

	bool user_exists(const std::string& username) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::read_transaction tx(conn);
			pqxx::result rows = tx.exec_params(
				"SELECT id FROM users WHERE username = $1",
				username);
			return !rows.empty();
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	}

	bool delete_user(const std::string& username) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::work tx(conn);
			tx.exec_params(
				"DELETE FROM users WHERE username = $1",
				username);
			tx.commit();
			std::cout << "User deleted: " << username << std::endl;
			return true;
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	}
	
	bool update_password(const std::string& username, const std::string& new_password) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::work tx(conn);
			tx.exec_params(
				"UPDATE users SET password = $1 WHERE username = $2",
				new_password, username);
			tx.commit();
			std::cout << "Password updated for user: " << username << std::endl;
			return true;
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	}

	bool generate_api_key(const std::string& username, std::string& api_key, int user_id) {
		try {
			pqxx::connection conn(connection_string);
			pqxx::work tx(conn);
			pqxx::result rows = tx.exec_params(
				"SELECT gen_random_uuid();"
			);
			api_key = rows[0][0].c_str();

			
			pqxx::result rows2 = tx.exec_params(
				"INSERT INTO api_keys (key_hash, user_id, expires_at) "
				"VALUES (encode(sha256($1::bytea), 'hex'), $2, NOW() + INTERVAL '30 days') "
				"RETURNING user_id;",
				api_key, user_id
			);
			
			if (rows2.empty()) {
				std::cerr << "No rows inserted!\n";
				return false;
			}

			std::cout << "Inserted API key for user ID: "
				<< rows2[0][0].as<int>() << "\n";

			tx.commit();
			return true;
		}
		catch (const std::exception& e) {
			std::cerr << "Database error: " << e.what() << "\n";
		}
		return false;
	
	}
   
private:
    const std::string connection_string = "host=localhost port=5432 dbname=alphaduplication user=harry";

};

int main() {

	Database db;
	


	httplib::Server server;
	
	server.Post("/login", [&db](const httplib::Request& req, httplib::Response& res) {
		try {
			auto body = nlohmann::json::parse(req.body);
			std::cout << "Received: " << body.at("username").get<std::string>() << std::endl;
			std::string username = body.at("username").get<std::string>();
			std::string password = body.at("password").get<std::string>();
			std::string api_key;
			int user_id;
			if (db.login(username, password, user_id)) {
				if (db.generate_api_key(username, api_key, user_id)) {
					nlohmann::json response;
					res.status = 200;
					response["success"] = true;
					response["api_key"] = api_key;
					res.set_content(response.dump(), "application/json");

				}
				else {
					res.status = 401;
				}
				
			} else {
				res.status = 401;
			}
		}
		catch (const nlohmann::json::exception&) {
			res.status = 400;
		}
		});

	

	std::cout << "Listening on port 5000" << std::endl;
	if (!server.listen("127.0.0.1", 5000)) {
		std::cerr << "Could not start server" << std::endl;
		return 1;
	}


	
}
