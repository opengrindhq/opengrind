#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostCover(int n, vector<vector<int>>& orders) {
        vector<vector<pair<int, int>>> starts(n);
        for (auto& order : orders) starts[order[0]].push_back({order[2], order[1]});
        vector<long long> best(n + 1, 0);  // best[k]: the cheapest way to serve the first k dishes
        // (total, right) of the orders that have started
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int k = 1; k <= n; k++) {
            int dish = k - 1;
            for (auto& [cost, right] : starts[dish]) {
                long long total = best[dish] + cost;
                heap.push({total, right});
            }
            // An order that ended before this dish can't serve it or any later one.
            while (heap.top().second < dish) heap.pop();
            long long cheapest = heap.top().first;
            best[k] = cheapest;
        }
        return (int)best[n];
    }
};
