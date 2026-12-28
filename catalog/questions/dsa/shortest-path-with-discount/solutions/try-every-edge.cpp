#include <algorithm>
#include <climits>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long shortestWithDiscount(int n, vector<vector<int>>& edges) {
        vector<int> prices;
        for (auto& edge : edges) prices.push_back(edge[2]);
        // First the walk that uses no coupon at all.
        long best = cheapest(n, edges, prices);
        for (size_t i = 0; i < edges.size(); i++) {
            int w = edges[i][2];
            int half = w / 2;
            prices[i] = half;
            long cost = cheapest(n, edges, prices);
            best = min(best, cost);
            prices[i] = w;
        }
        return best;
    }

private:
    // Plain cheapest route from node 1 to node n, where edge i costs prices[i].
    long cheapest(int n, const vector<vector<int>>& edges, const vector<int>& prices) {
        vector<vector<pair<int, int>>> adj(n + 1);
        for (size_t i = 0; i < edges.size(); i++) adj[edges[i][0]].push_back({edges[i][1], prices[i]});
        const long INF = LONG_MAX / 4;
        vector<long> dist(n + 1, INF);
        using Entry = pair<long, int>;
        priority_queue<Entry, vector<Entry>, greater<Entry>> heap;
        dist[1] = 0;
        heap.push({0, 1});
        while (!heap.empty()) {
            auto [d, a] = heap.top();
            heap.pop();
            if (d > dist[a]) continue;
            for (auto [b, price] : adj[a]) {
                if (d + price < dist[b]) {
                    dist[b] = d + price;
                    heap.push({d + price, b});
                }
            }
        }
        return dist[n];
    }
};
