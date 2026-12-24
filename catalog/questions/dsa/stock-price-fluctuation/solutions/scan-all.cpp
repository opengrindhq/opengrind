#include <algorithm>
#include <unordered_map>
using namespace std;

class StockPrice {
    unordered_map<int, int> prices;  // timestamp -> price

public:
    StockPrice() {}

    void update(int timestamp, int price) {
        prices[timestamp] = price;
    }

    int current() {
        int latest = 0;
        for (const auto& record : prices) latest = max(latest, record.first);
        return prices[latest];
    }

    int maximum() {
        int highest = prices.begin()->second;
        for (const auto& record : prices) highest = max(highest, record.second);
        return highest;
    }

    int minimum() {
        int lowest = prices.begin()->second;
        for (const auto& record : prices) lowest = min(lowest, record.second);
        return lowest;
    }
};
