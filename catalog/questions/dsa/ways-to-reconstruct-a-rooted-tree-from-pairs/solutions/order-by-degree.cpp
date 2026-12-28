#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int checkWays(vector<vector<int>>& pairs) {
        vector<vector<bool>> adj(501, vector<bool>(501, false));
        vector<int> deg(501, 0);
        vector<bool> present(501, false);
        for (auto& pair : pairs) {
            int x = pair[0], y = pair[1];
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
        vector<int> counts(n);
        for (int i = 0; i < n; i++) counts[i] = deg[nodes[i]];
        // The root is paired with every other node.
        if (counts[0] != n - 1) return 0;
        vector<int> rank(501, -1);
        for (int i = 0; i < n; i++) rank[nodes[i]] = i;
        // The tree is a list of [node, parent], and anc holds every node above each node.
        vector<pair<int, int>> tree = {{nodes[0], -1}};
        vector<vector<bool>> anc(501, vector<bool>(501, false));
        bool twin = false;
        for (int idx = 1; idx < n; idx++) {
            int v = nodes[idx];
            // The nearest earlier partner is the deepest ancestor, which is the parent.
            int p = -1;
            for (int u = 1; u <= 500; u++) {
                if (adj[v][u] && rank[u] < idx && (p == -1 || rank[u] > rank[p])) p = u;
            }
            if (p == -1) return 0;
            tree.push_back({v, p});
            vector<bool> above = anc[p];
            above[p] = true;
            anc[v] = above;
            int parentPairs = counts[rank[p]], ownPairs = counts[idx];
            // A parent with as many pairs as its child has only that child, so the two can swap places.
            if (parentPairs == ownPairs) twin = true;
        }
        // Every pair must be an ancestor link, and the tree must have no other links.
        for (auto& pair : pairs) {
            int x = pair[0], y = pair[1];
            if (!anc[y][x] && !anc[x][y]) return 0;
        }
        long long links = 0;
        for (int v : nodes) {
            for (int u = 1; u <= 500; u++) {
                if (anc[v][u]) links++;
            }
        }
        if (links != (long long)pairs.size()) return 0;
        return twin ? 2 : 1;
    }
};
