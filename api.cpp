#include <httplib.h>
#include <nlohmann/json.hpp>
#include <cstdlib>
#include <iostream>

int main() {
    const char* key = std::getenv("API_KEY");
    if (!key) {
        std::cerr << "API_KEY not set" << std::endl;
        return 1;
    }

    httplib::Server server;

    server.Post("/message", [key](const httplib::Request& req, httplib::Response& res) {
        if (req.get_header_value("X-API-Key") != key) {
            res.status = 401;
            return;
        }

        try {
            auto body = nlohmann::json::parse(req.body);
            std::cout << "Received: " << body.at("text").get<std::string>() << std::endl;
            res.status = 200;
        } catch (const nlohmann::json::exception&) {
            res.status = 400;
        }
    });

    std::cout << "Listening on port 5000" << std::endl;
    if (!server.listen("127.0.0.1", 5000)) {
        std::cerr << "Could not start server" << std::endl;
        return 1;
    }
}
