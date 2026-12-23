#include <functional>
#include <limits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(int n, vector<vector<int>>& roads) {
        const long long MOD = 1000000007LL;
        vector<vector<pair<int, long long>>> adj(n);
        for (auto &road : roads) {
            adj[road[0]].push_back({road[1], road[2]});
            adj[road[1]].push_back({road[0], road[2]});
        }
        const long long INF = numeric_limits<long long>::max();
        vector<long long> dist(n, INF);
        vector<long long> ways(n, 0);
        dist[0] = 0;
        ways[0] = 1;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push({0, 0});
        while (!heap.empty()) {
            long long d = heap.top().first;
            int u = heap.top().second;
            heap.pop();
            if (d > dist[u]) continue;
            for (auto &edge : adj[u]) {
                int v = edge.first;
                long long t = edge.second;
                long long arrival = d + t;
                if (arrival < dist[v]) {
                    dist[v] = arrival;
                    ways[v] = ways[u];
                    heap.push({arrival, v});
                } else if (arrival == dist[v]) {
                    ways[v] = (ways[v] + ways[u]) % MOD;
                }
            }
        }
        return (int)ways[n - 1];
    }
};
