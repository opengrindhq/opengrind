#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumScore(vector<int>& nums, vector<vector<int>>& edges) {
        int n = nums.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Root the tree at node 0. Each subtree is one contiguous block of this visiting order.
        vector<int> parent(n, -1), position(n), order, size(n, 1), subtreeXor(nums);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            position[u] = order.size();
            order.push_back(u);
            for (int w : adj[u]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    stack.push_back(w);
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i], p = parent[u];
            if (p >= 0) {
                size[p] += size[u];
                subtreeXor[p] ^= subtreeXor[u];
            }
        }
        int total = subtreeXor[0];
        auto below = [&](int u, int v) {
            return position[u] <= position[v] && position[v] < position[u] + size[u];
        };

        int best = INT_MAX;
        for (int u = 1; u < n; u++) {
            for (int v = u + 1; v < n; v++) {
                int x, y, z;
                if (below(u, v)) {
                    x = subtreeXor[v];
                    y = subtreeXor[u] ^ subtreeXor[v];
                    z = total ^ subtreeXor[u];
                } else if (below(v, u)) {
                    x = subtreeXor[u];
                    y = subtreeXor[v] ^ subtreeXor[u];
                    z = total ^ subtreeXor[v];
                } else {
                    x = subtreeXor[u];
                    y = subtreeXor[v];
                    z = total ^ subtreeXor[u] ^ subtreeXor[v];
                }
                best = min(best, max({x, y, z}) - min({x, y, z}));
            }
        }
        return best;
    }
};
