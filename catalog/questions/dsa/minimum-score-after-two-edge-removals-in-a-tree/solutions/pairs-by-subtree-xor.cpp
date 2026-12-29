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
        vector<int> parent(n, -1), position(n), order, size(n, 1), end(n), subtreeXor(nums);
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
        // Backwards, so every node below has already been folded in when a node's turn comes.
        for (int i = n - 1; i >= 0; i--) {
            int node = order[i], p = parent[node];
            end[node] = position[node] + size[node];
            if (p >= 0) {
                size[p] += size[node];
                subtreeXor[p] ^= subtreeXor[node];
            }
        }
        int total = subtreeXor[0];
        // True when node v lies inside the subtree of node u.
        auto below = [&](int u, int v) {
            return position[u] <= position[v] && position[v] < end[u];
        };

        int best = INT_MAX;
        for (int u = 1; u < n - 1; u++) {
            for (int v = u + 1; v < n; v++) {
                int pieceU, pieceV, rest;
                if (below(u, v)) {
                    // v hangs below u, so u's piece is its subtree without v's.
                    pieceU = subtreeXor[u] ^ subtreeXor[v];
                    pieceV = subtreeXor[v];
                    rest = total ^ subtreeXor[u];
                } else if (below(v, u)) {
                    pieceU = subtreeXor[u];
                    pieceV = subtreeXor[v] ^ subtreeXor[u];
                    rest = total ^ subtreeXor[v];
                } else {
                    pieceU = subtreeXor[u];
                    pieceV = subtreeXor[v];
                    rest = total ^ subtreeXor[u] ^ subtreeXor[v];
                }
                int high = max({pieceU, pieceV, rest});
                int low = min({pieceU, pieceV, rest});
                int score = high - low;
                best = min(best, score);
            }
        }
        return best;
    }
};
