#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minProductPath(int n, vector<vector<int>>& edges, int src, int dest) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) adj[e[0]].push_back({e[1], e[2]});
        vector<long long> best(n, -1);
        vector<bool> done(n, false);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
        best[src] = 1;
        pq.push({1, src});
        while (!pq.empty()) {
            auto [prod, u] = pq.top();
            pq.pop();
            if (done[u]) continue;
            done[u] = true;
            if (u == dest) return prod;
            for (auto [v, w] : adj[u]) {
                long long next = prod * w;
                if (!done[v] && (best[v] < 0 || next < best[v])) {
                    best[v] = next;
                    pq.push({next, v});
                }
            }
        }
        return -1;
    }
};
