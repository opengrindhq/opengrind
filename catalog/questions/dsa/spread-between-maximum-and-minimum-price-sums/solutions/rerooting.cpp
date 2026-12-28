#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long bestSpread(int n, vector<vector<int>>& edges, vector<int>& price) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Walk the tree from node 0 with a list, so no recursion is needed. Parents come before children.
        vector<int> parent(n, -1);
        vector<char> seen(n, 0);
        seen[0] = 1;
        vector<int> order = {0};
        for (size_t i = 0; i < order.size(); i++) {
            int node = order[i];
            for (int near : adj[node]) {
                if (!seen[near]) {
                    seen[near] = 1;
                    parent[near] = node;
                    order.push_back(near);
                }
            }
        }

        // down[v]: the best path that starts at v and stays in its subtree, v's price included.
        // top1[v] and top2[v]: the two best downs among v's children. 0 means there is none.
        vector<long long> down(n, 0), top1(n, 0), top2(n, 0);
        vector<int> top1Child(n, -1);
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            down[v] = price[v] + top1[v];
            int p = parent[v];
            if (p >= 0) {
                if (down[v] > top1[p]) {
                    top2[p] = top1[p];
                    top1[p] = down[v];
                    top1Child[p] = v;
                } else if (down[v] > top2[p]) {
                    top2[p] = down[v];
                }
            }
        }

        // up[c]: the best path that starts at c's parent u and never enters c's subtree.
        vector<long long> up(n, 0);
        long long best = 0;
        for (int u : order) {
            for (int c : adj[u]) {
                if (c == parent[u]) continue;
                long long other = top1Child[u] == c ? top2[u] : top1[u];
                long long longer = max(up[u], other);
                up[c] = price[u] + longer;
                best = max({best, down[c], up[c]});
            }
        }
        return best;
    }
};
