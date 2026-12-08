#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long totalTravel(int n, vector<vector<int>>& edges, vector<int>& battles) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int levels = 1;
        while ((1 << levels) < n) levels++;
        vector<int> parent(n, 0), depth(n, 0);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> order{0};
        for (size_t i = 0; i < order.size(); i++) {
            int x = order[i];
            for (int y : adj[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    parent[y] = x;
                    depth[y] = depth[x] + 1;
                    order.push_back(y);
                }
            }
        }
        vector<vector<int>> up(levels, vector<int>(n));
        up[0] = parent;
        for (int k = 1; k < levels; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int k = 0; diff; k++, diff >>= 1)
                if (diff & 1) a = up[k][a];
            if (a == b) return a;
            for (int k = levels - 1; k >= 0; k--)
                if (up[k][a] != up[k][b]) {
                    a = up[k][a];
                    b = up[k][b];
                }
            return up[0][a];
        };
        long long total = 0;
        int cur = 0;
        for (int b : battles) {
            int c = lca(cur, b);
            total += depth[cur] + depth[b] - 2 * depth[c];
            cur = b;
        }
        return total;
    }
};
