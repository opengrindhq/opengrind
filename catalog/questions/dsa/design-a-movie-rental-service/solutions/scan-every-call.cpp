#include <algorithm>
#include <map>
#include <set>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class MovieRentingSystem {
    map<pair<int, int>, int> copies;  // (shop, movie) -> price
    set<pair<int, int>> rented;       // the copies that are out now

public:
    MovieRentingSystem(int n, vector<vector<int>>& entries) {
        for (auto& e : entries) copies[{e[0], e[1]}] = e[2];
    }

    vector<int> search(int movie) {
        vector<pair<int, int>> options;  // (price, shop)
        for (auto& [key, price] : copies) {
            if (key.second == movie && !rented.count(key)) options.push_back({price, key.first});
        }
        sort(options.begin(), options.end());
        vector<int> shops;
        for (size_t i = 0; i < options.size() && i < 5; i++) shops.push_back(options[i].second);
        return shops;
    }

    void rent(int shop, int movie) { rented.insert({shop, movie}); }

    void drop(int shop, int movie) { rented.erase({shop, movie}); }

    vector<vector<int>> report() {
        vector<tuple<int, int, int>> options;  // (price, shop, movie)
        for (auto& [key, price] : copies) {
            if (rented.count(key)) options.push_back({price, key.first, key.second});
        }
        sort(options.begin(), options.end());
        vector<vector<int>> result;
        for (size_t i = 0; i < options.size() && i < 5; i++) {
            result.push_back({get<1>(options[i]), get<2>(options[i])});
        }
        return result;
    }
};
