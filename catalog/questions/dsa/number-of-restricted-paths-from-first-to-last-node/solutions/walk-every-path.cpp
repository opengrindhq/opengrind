#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;

    // Every path that keeps getting nearer, walked one at a time.
    long long walk(int node, int n, const vector<vector<pair<int, int>>>& graph, const vector<long long>& dist) {
        if (node == n) return 1;
        long long total = 0;
        long long here = dist[node];
        for (auto& [nxt, w] : graph[node]) {
            long long there = dist[nxt];
            if (there < here) total += walk(nxt, n, graph, dist);
        }
        return total % MOD;
    }

public:
    int countRestrictedPaths(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, int>>> graph(n + 1);
        for (auto& e : edges) {
            graph[e[0]].push_back({e[1], e[2]});
            graph[e[1]].push_back({e[0], e[2]});
        }

        // Shortest weighted distance from every node to node n.
        const long long INF = LLONG_MAX / 4;
        vector<long long> dist(n + 1, INF);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        dist[n] = 0;
        heap.push({0, n});
        while (!heap.empty()) {
            long long d = heap.top().first;
            int u = heap.top().second;
            heap.pop();
            if (d > dist[u]) continue; // Out of date: a shorter distance for u was already handled.
            for (auto& [v, w] : graph[u]) {
                long long through = d + w;
                if (through < dist[v]) {
                    dist[v] = through;
                    heap.push({through, v});
                }
            }
        }

        return (int)walk(1, n, graph, dist);
    }
};
