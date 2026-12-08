#include <algorithm>
#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countRestrictedPaths(int n, vector<vector<int>>& edges) {
        const long long MOD = 1000000007LL;
        vector<vector<pair<int, int>>> graph(n + 1);
        for (auto& e : edges) {
            graph[e[0]].push_back({e[1], e[2]});
            graph[e[1]].push_back({e[0], e[2]});
        }

        // Shortest weighted distance from every node to node n.
        const long long INF = LLONG_MAX / 4;
        vector<long long> dist(n + 1, INF);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
        dist[n] = 0;
        pq.push({0, n});
        while (!pq.empty()) {
            long long d = pq.top().first;
            int u = pq.top().second;
            pq.pop();
            if (d > dist[u]) continue;
            for (auto& edge : graph[u]) {
                if (d + edge.second < dist[edge.first]) {
                    dist[edge.first] = d + edge.second;
                    pq.push({dist[edge.first], edge.first});
                }
            }
        }

        // Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i + 1;
        sort(order.begin(), order.end(), [&](int a, int b) { return dist[a] < dist[b]; });
        vector<long long> ways(n + 1, 0);
        ways[n] = 1;
        for (int u : order) {
            if (u == n) continue;
            for (auto& edge : graph[u]) {
                if (dist[edge.first] < dist[u]) {
                    ways[u] = (ways[u] + ways[edge.first]) % MOD;
                }
            }
        }
        return (int)ways[1];
    }
};
