#include <iostream>
#include <string>
#include <pqxx/pqxx> //postgre library

pqxx::connection conn("host=localhost port=5432 dbname=alphaduplication user=harry");
pqxx::work tx(conn);

int main() {
    try {
        

        // $1 keeps user input out of the SQL text
        std::string username = "harry";
        pqxx::result rows = tx.exec_params(
            "SELECT id, username FROM users WHERE username = $1", username);

        for (const auto& row : rows)
            std::cout << row["id"].as<int>() << " "
            << row["username"].as<std::string>() << "\n";

        tx.commit();   // needed to keep any inserts or updates
    }
    catch (const std::exception& e) {
        std::cerr << "Database error: " << e.what() << "\n";
        return 1;
    }
}