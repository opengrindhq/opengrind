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
        vector<int> parent(n, -1), depth(n, 0), size(n, 1), heavy(n, -1), head(n, 0), pos(n, 0), order, line;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            order.push_back(u);
            for (int w : adj[u]) {
                if (w != parent[u]) {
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
        stack = {0};
        while (!stack.empty()) {
            int top = stack.back();
            stack.pop_back();
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = (int)line.size();
                line.push_back(u);
                for (int w : adj[u]) {
                    if (w != parent[u] && w != heavy[u]) stack.push_back(w);
                }
            }
        }
        vector<int> tree(2 * n, 0);
        for (int u = 0; u < n; ++u) tree[n + pos[u]] = 1 << (letters[u] - 'a');
        for (int i = n - 1; i > 0; --i) tree[i] = tree[2 * i] | tree[2 * i + 1];
        auto rangeOr = [&](int start, int end) {
            int res = 0, l = n + start, r = n + end + 1;
            while (l < r) {
                if (l & 1) {
                    int node = l++;
                    int block = tree[node];
                    res |= block;
                }
                if (r & 1) {
                    int node = --r;
                    int block = tree[node];
                    res |= block;
                }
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
                while (i > 1) {
                    i >>= 1;
                    int left = tree[2 * i], right = tree[2 * i + 1];
                    int both = left | right;
                    tree[i] = both;
                }
            } else {
                int u = op[1], v = op[2], found = 0;
                while (head[u] != head[v]) {
                    if (depth[head[u]] < depth[head[v]]) swap(u, v);
                    int top = head[u], up = parent[top];
                    int start = pos[top], end = pos[u];
                    int piece = rangeOr(start, end);
                    found |= piece;
                    u = up;
                }
                if (depth[u] > depth[v]) swap(u, v);
                int start = pos[u], end = pos[v];
                int piece = rangeOr(start, end);
                found |= piece;
                int count = __builtin_popcount(found);
                power = power * 3 % MOD;
                total = (total + count * power) % MOD;
            }
        }
        return (int)total;
    }
};
