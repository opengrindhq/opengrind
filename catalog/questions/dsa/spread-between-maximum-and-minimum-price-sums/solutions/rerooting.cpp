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
        vector<int> parent(n, -1);
        vector<int> order = {0};
        vector<char> seen(n, 0);
        seen[0] = 1;
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (!seen[v]) {
                    seen[v] = 1;
                    parent[v] = u;
                    order.push_back(v);
                }
            }
        }

        vector<long long> down(n, 0), top1(n, 0), top2(n, 0);
        vector<int> top1Child(n, -1);
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            down[u] = price[u] + top1[u];
            int p = parent[u];
            if (p >= 0) {
                if (down[u] > top1[p]) {
                    top2[p] = top1[p];
                    top1[p] = down[u];
                    top1Child[p] = u;
                } else if (down[u] > top2[p]) {
                    top2[p] = down[u];
                }
            }
        }

        vector<long long> up(n, 0);
        long long best = 0;
        for (int u : order) {
            for (int c : adj[u]) {
                if (c == parent[u]) continue;
                long long other = top1Child[u] == c ? top2[u] : top1[u];
                up[c] = price[u] + max(up[u], other);
                best = max(best, max(down[c], up[c]));
            }
        }
        return best;
    }
};
