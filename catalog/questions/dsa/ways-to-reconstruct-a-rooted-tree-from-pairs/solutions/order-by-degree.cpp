#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int checkWays(vector<vector<int>>& pairs) {
        vector<vector<bool>> adj(501, vector<bool>(501, false));
        vector<int> deg(501, 0);
        vector<bool> present(501, false);
        for (auto& p : pairs) {
            int x = p[0], y = p[1];
            adj[x][y] = true;
            adj[y][x] = true;
            deg[x]++;
            deg[y]++;
            present[x] = true;
            present[y] = true;
        }
        // Most pairs first; labels stay ascending among equal counts.
        vector<int> nodes;
        for (int v = 1; v <= 500; v++) {
            if (present[v]) nodes.push_back(v);
        }
        stable_sort(nodes.begin(), nodes.end(), [&](int a, int b) { return deg[a] > deg[b]; });
        int n = nodes.size();
        // The root is paired with every other node.
        if (deg[nodes[0]] != n - 1) return 0;
        vector<int> rank(501, -1);
        for (int i = 0; i < n; i++) rank[nodes[i]] = i;
        vector<vector<bool>> anc(501, vector<bool>(501, false));
        bool twin = false;
        for (int idx = 1; idx < n; idx++) {
            int v = nodes[idx];
            // The nearest earlier partner is the parent.
            int best = -1;
            for (int u = 1; u <= 500; u++) {
                if (adj[v][u] && rank[u] < idx && (best == -1 || rank[u] > rank[best])) best = u;
            }
            if (best == -1) return 0;
            anc[v] = anc[best];
            anc[v][best] = true;
            if (deg[best] == deg[v]) twin = true;
        }
        for (auto& p : pairs) {
            int x = p[0], y = p[1];
            if (!anc[y][x] && !anc[x][y]) return 0;
        }
        long long total = 0;
        for (int v : nodes) {
            for (int u = 1; u <= 500; u++) {
                if (anc[v][u]) total++;
            }
        }
        if (total != (long long)pairs.size()) return 0;
        return twin ? 2 : 1;
    }
};
