#include <vector>
using namespace std;

class Solution {
public:
    int networkDelayTime(vector<vector<int>>& times, int n, int k) {
        const int INF = 1 << 30;
        vector<vector<pair<int, int>>> adj(n + 1);
        for (auto& e : times) adj[e[0]].push_back({e[1], e[2]});
        vector<int> best(n + 1, INF);
        vector<bool> done(n + 1, false);
        best[k] = 0;
        for (int round = 0; round < n; round++) {
            // Settle the unsettled node with the smallest known time; no later link can make it smaller.
            int u = -1;
            for (int node = 1; node <= n; node++)
                if (!done[node] && best[node] < INF && (u == -1 || best[node] < best[u])) u = node;
            if (u == -1) break;
            done[u] = true;
            for (auto& e : adj[u]) {
                int v = e.first, w = e.second;
                int arrival = best[u] + w;
                if (arrival < best[v]) best[v] = arrival;
            }
        }
        int worst = 0;
        for (int node = 1; node <= n; node++) worst = max(worst, best[node]);
        return worst == INF ? -1 : worst;
    }
};
