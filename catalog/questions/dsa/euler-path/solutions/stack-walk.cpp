#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> eulerPath(int n, vector<vector<int>>& edges) {
        int m = edges.size();
        vector<vector<pair<int, int>>> adj(n);
        vector<int> deg(n, 0);
        for (int i = 0; i < m; i++) {
            int u = edges[i][0], v = edges[i][1];
            adj[u].push_back({v, i});
            adj[v].push_back({u, i});
            deg[u]++;
            deg[v]++;
        }
        vector<int> odd;
        for (int v = 0; v < n; v++)
            if (deg[v] % 2 == 1) odd.push_back(v);
        if (odd.size() != 0 && odd.size() != 2) return {-1};
        int start = odd.empty() ? edges[0][0] : odd[0];
        vector<bool> used(m, false);
        vector<int> ptr(n, 0), pending = {start}, walk;
        while (!pending.empty()) {
            int v = pending.back();
            while (ptr[v] < (int)adj[v].size() && used[adj[v][ptr[v]].second]) ptr[v]++;
            if (ptr[v] == (int)adj[v].size()) {
                walk.push_back(v);
                pending.pop_back();
            } else {
                int w = adj[v][ptr[v]].first, i = adj[v][ptr[v]].second;
                used[i] = true;
                pending.push_back(w);
            }
        }
        if ((int)walk.size() != m + 1) return {-1};
        reverse(walk.begin(), walk.end());
        return walk;
    }
};
