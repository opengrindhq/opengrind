#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> adj;
    vector<int> disc, low;
    int timer, blocks;

    void dfs(int u, int parent) {
        disc[u] = low[u] = ++timer;
        for (int v : adj[u]) {
            if (v == parent) continue;
            if (disc[v] == 0) {
                dfs(v, u);
                low[u] = min(low[u], low[v]);
                if (low[v] >= disc[u]) blocks++;
            } else {
                low[u] = min(low[u], disc[v]);
            }
        }
    }

public:
    int countBiconnected(int n, vector<vector<int>>& edges) {
        adj.assign(n + 1, vector<int>());
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        disc.assign(n + 1, 0);
        low.assign(n + 1, 0);
        timer = 0;
        blocks = 0;
        for (int s = 1; s <= n; s++) {
            if (disc[s] == 0 && !adj[s].empty()) dfs(s, 0);
        }
        return blocks;
    }
};
