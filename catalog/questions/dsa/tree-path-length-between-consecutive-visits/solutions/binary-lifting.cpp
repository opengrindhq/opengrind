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

        // Walk out from the root once, noting each node's parent and depth.
        vector<int> parent(n, 0), depth(n, 0);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> order{0};
        for (size_t i = 0; i < order.size(); i++) {
            int node = order[i];
            for (int near : adj[node]) {
                if (!seen[near]) {
                    seen[near] = true;
                    parent[near] = node;
                    depth[near] = depth[node] + 1;
                    order.push_back(near);
                }
            }
        }

        // up[j][v] is the node 2^j steps above v. A jump that would pass the root stays on it.
        int levels = 1;
        while ((1 << levels) < n) levels++;
        vector<vector<int>> up(levels, vector<int>(n));
        up[0] = parent;
        for (int j = 1; j < levels; j++) {
            for (int v = 0; v < n; v++) {
                int mid = up[j - 1][v];  // halfway there
                up[j][v] = up[j - 1][mid];
            }
        }

        auto lca = [&](int x, int y) {
            if (depth[x] < depth[y]) swap(x, y);
            // Lift the deeper node by the gap between the depths, one binary digit at a time.
            int gap = depth[x] - depth[y];
            for (int k = 0, rest = gap; rest > 0; k++, rest >>= 1) {
                int digit = rest & 1;
                if (digit) x = up[k][x];
            }
            if (x == y) return x;
            // Climb together, longest jump first, but never onto a shared node.
            for (int size = levels - 1; size >= 0; size--) {
                int upX = up[size][x], upY = up[size][y];
                if (upX != upY) {
                    x = upX;
                    y = upY;
                }
            }
            int above = up[0][x];  // both now stand right under it
            return above;
        };

        long long total = 0;
        int cur = 0;
        for (int b : battles) {
            int meet = lca(cur, b);
            int leg = depth[cur] + depth[b] - 2 * depth[meet];
            total += leg;
            cur = b;
        }
        return total;
    }
};
