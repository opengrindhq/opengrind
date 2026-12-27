#include <functional>
#include <queue>
#include <tuple>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class MovieRentingSystem {
    using Pair = pair<int, int>;  // (price, shop)
    using Rental = tuple<int, int, int>;  // (price, shop, movie)

    unordered_map<long long, int> price;
    unordered_set<long long> rented, inAvailable, inRented;
    unordered_map<int, priority_queue<Pair, vector<Pair>, greater<Pair>>> available;
    priority_queue<Rental, vector<Rental>, greater<Rental>> rentedHeap;

    static long long key(int shop, int movie) { return (long long)shop * 10001 + movie; }

public:
    MovieRentingSystem(int n, vector<vector<int>>& entries) {
        for (auto& e : entries) {
            long long k = key(e[0], e[1]);
            price[k] = e[2];
            available[e[1]].push({e[2], e[0]});
            inAvailable.insert(k);
        }
    }

    vector<int> search(int movie) {
        vector<int> shops;
        auto it = available.find(movie);
        if (it == available.end()) return shops;
        auto& heap = it->second;
        vector<Pair> found;
        while (!heap.empty() && found.size() < 5) {
            Pair top = heap.top();
            heap.pop();
            long long k = key(top.second, movie);
            bool isRented = rented.count(k) > 0;
            if (isRented) {
                inAvailable.erase(k);
                continue;
            }
            found.push_back(top);
        }
        for (auto& f : found) {
            heap.push(f);
            shops.push_back(f.second);
        }
        return shops;
    }

    void rent(int shop, int movie) {
        long long k = key(shop, movie);
        rented.insert(k);
        if (inRented.insert(k).second) rentedHeap.push({price[k], shop, movie});
    }

    void drop(int shop, int movie) {
        long long k = key(shop, movie);
        rented.erase(k);
        if (inAvailable.insert(k).second) available[movie].push({price[k], shop});
    }

    vector<vector<int>> report() {
        vector<Rental> found;
        while (!rentedHeap.empty() && found.size() < 5) {
            Rental top = rentedHeap.top();
            rentedHeap.pop();
            long long k = key(get<1>(top), get<2>(top));
            bool isFree = rented.count(k) == 0;
            if (isFree) {
                inRented.erase(k);
                continue;
            }
            found.push_back(top);
        }
        vector<vector<int>> result;
        for (auto& f : found) {
            rentedHeap.push(f);
            result.push_back({get<1>(f), get<2>(f)});
        }
        return result;
    }
};
