#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctLettersOnPaths(int n, string letters, vector<vector<int>>& edges, vector<vector<int>>& ops) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), depth(n, 0), size(n, 1), heavy(n, -1), head(n, 0), pos(n, 0), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            order.push_back(u);
            for (int w : adj[u]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    depth[w] = depth[u] + 1;
                    stack.push_back(w);
                }
            }
        }
        for (int i = n - 1; i >= 0; --i) {
            int u = order[i];
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        for (int u = 0; u < n; ++u) {
            int p = parent[u];
            if (p >= 0 && (heavy[p] == -1 || size[u] > size[heavy[p]])) heavy[p] = u;
        }
        int counter = 0;
        stack = {0};
        while (!stack.empty()) {
            int top = stack.back();
            stack.pop_back();
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = counter++;
                for (int w : adj[u]) {
                    if (w != parent[u] && w != heavy[u]) stack.push_back(w);
                }
            }
        }
        vector<int> tree(2 * n, 0);
        for (int u = 0; u < n; ++u) tree[n + pos[u]] = 1 << (letters[u] - 'a');
        for (int i = n - 1; i > 0; --i) tree[i] = tree[2 * i] | tree[2 * i + 1];
        auto rangeOr = [&](int l, int r) {
            int res = 0;
            l += n;
            r += n + 1;
            while (l < r) {
                if (l & 1) res |= tree[l++];
                if (r & 1) res |= tree[--r];
                l >>= 1;
                r >>= 1;
            }
            return res;
        };
        long long total = 0, power = 1;
        for (auto& op : ops) {
            if (op[0] == 1) {
                int i = n + pos[op[1]];
                tree[i] = 1 << op[2];
                for (i >>= 1; i > 0; i >>= 1) tree[i] = tree[2 * i] | tree[2 * i + 1];
            } else {
                power = power * 3 % MOD;
                int u = op[1], v = op[2], res = 0;
                while (head[u] != head[v]) {
                    if (depth[head[u]] < depth[head[v]]) swap(u, v);
                    res |= rangeOr(pos[head[u]], pos[u]);
                    u = parent[head[u]];
                }
                if (depth[u] > depth[v]) swap(u, v);
                res |= rangeOr(pos[u], pos[v]);
                total = (total + __builtin_popcount(res) * power) % MOD;
            }
        }
        return (int)total;
    }
};
