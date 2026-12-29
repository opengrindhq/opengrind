#include <algorithm>
#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minCostFromEachCity(int n, vector<vector<int>>& roads, vector<int>& appleCost, int k) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& r : roads) {
            adj[r[0]].push_back({r[1], r[2]});
            adj[r[1]].push_back({r[0], r[2]});
        }
        vector<long long> answer;
        for (int start = 0; start < n; start++) {
            vector<long long> dist(n, LLONG_MAX);
            dist[start] = 0;
            priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
            heap.push({0, start});
            while (!heap.empty()) {
                auto [d, u] = heap.top();
                heap.pop();
                if (d > dist[u]) continue;
                for (auto [v, w] : adj[u]) {
                    if (d + w < dist[v]) {
                        dist[v] = d + w;
                        heap.push({dist[v], v});
                    }
                }
            }
            long long best = LLONG_MAX;
            for (int city = 0; city < n; city++) {
                if (dist[city] == LLONG_MAX) continue;
                long long total = (k + 1) * dist[city] + appleCost[city];
                best = min(best, total);
            }
            answer.push_back(best);
        }
        return answer;
    }
};
