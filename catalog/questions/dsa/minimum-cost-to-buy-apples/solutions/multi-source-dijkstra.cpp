#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minCostFromEachCity(int n, vector<vector<int>>& roads, vector<int>& appleCost, int k) {
        vector<vector<pair<int, long long>>> adj(n);
        for (auto& r : roads) {
            long long cost = (long long)(k + 1) * r[2];
            adj[r[0]].push_back({r[1], cost});
            adj[r[1]].push_back({r[0], cost});
        }
        vector<long long> dist(appleCost.begin(), appleCost.end());
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int i = 0; i < n; i++) heap.push({dist[i], i});
        while (!heap.empty()) {
            auto [d, u] = heap.top();
            heap.pop();
            if (d > dist[u]) continue;
            for (auto [v, cost] : adj[u]) {
                long long total = d + cost;
                if (total < dist[v]) {
                    dist[v] = total;
                    heap.push({total, v});
                }
            }
        }
        return dist;
    }
};
