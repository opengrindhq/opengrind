#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int reachableNodes(vector<vector<int>>& edges, int maxMoves, int n) {
        vector<vector<pair<int, long long>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2] + 1});  // crossing an edge takes cnt + 1 steps
            adj[e[1]].push_back({e[0], e[2] + 1});
        }
        const long long INF = 1LL << 60;
        vector<long long> dist(n, INF);
        dist[0] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push({0, 0});
        while (!heap.empty()) {
            pair<long long, int> top = heap.top();
            heap.pop();
            long long d = top.first;
            int u = top.second;
            if (d > dist[u]) continue;
            for (auto& edge : adj[u]) {
                int v = edge.first;
                long long nd = d + edge.second;
                if (nd < dist[v]) {
                    dist[v] = nd;
                    heap.push({nd, v});
                }
            }
        }
        long long reachable = 0;
        for (int i = 0; i < n; i++)
            if (dist[i] <= maxMoves) reachable++;
        for (auto& e : edges) {
            long long fromU = max(0LL, maxMoves - dist[e[0]]);
            long long fromV = max(0LL, maxMoves - dist[e[1]]);
            reachable += min<long long>(e[2], fromU + fromV);
        }
        return (int)reachable;
    }
};
