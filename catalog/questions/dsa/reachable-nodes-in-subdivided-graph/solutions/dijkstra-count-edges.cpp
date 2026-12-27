#include <algorithm>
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
            int node = top.second;
            if (d > dist[node]) continue;  // out of date: a shorter route to this node was found after the push
            for (auto& [nxt, steps] : adj[node]) {
                long long arrival = d + steps;
                if (arrival < dist[nxt]) {
                    dist[nxt] = arrival;
                    heap.push({arrival, nxt});
                }
            }
        }
        long long reachable = 0;
        for (int i = 0; i < n; i++)
            if (dist[i] <= maxMoves) reachable++;
        for (auto& e : edges) {
            // Each end walks into the chain with the steps it has left, and there are only cnt new nodes.
            long long cnt = e[2];
            long long leftU = max(0LL, maxMoves - dist[e[0]]);
            long long leftV = max(0LL, maxMoves - dist[e[1]]);
            long long fromU = min(cnt, leftU);
            long long fromV = min(cnt, leftV);
            long long added = min(cnt, fromU + fromV);
            reachable += added;
        }
        return (int)reachable;
    }
};
