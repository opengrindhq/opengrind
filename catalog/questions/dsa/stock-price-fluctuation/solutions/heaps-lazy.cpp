#include <algorithm>
#include <functional>
#include <queue>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class StockPrice {
    unordered_map<int, int> prices;  // timestamp -> price, the only up-to-date record
    int latest = 0;                  // the largest timestamp recorded so far
    // (price, timestamp) entries; they may be outdated and are skipped when they reach the top.
    priority_queue<pair<int, int>> high;
    priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> low;

public:
    StockPrice() {}

    void update(int timestamp, int price) {
        prices[timestamp] = price;
        latest = max(latest, timestamp);
        high.push({price, timestamp});
        low.push({price, timestamp});
    }

    int current() {
        return prices[latest];
    }

    int maximum() {
        while (prices[high.top().second] != high.top().first) {
            high.pop();
        }
        return high.top().first;
    }

    int minimum() {
        while (prices[low.top().second] != low.top().first) {
            low.pop();
        }
        return low.top().first;
    }
};
