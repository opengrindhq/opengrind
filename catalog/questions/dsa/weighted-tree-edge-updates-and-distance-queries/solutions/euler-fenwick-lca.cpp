#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    long long weightedTreeQuerySum(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<int> parent(n, -1), weight(n, 0), depth(n, 0), tin(n, 0), size(n, 1), tout(n, 0), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> pending = {0};
        while (!pending.empty()) {
            int u = pending.back();
            pending.pop_back();
            tin[u] = (int)order.size();
            order.push_back(u);
            for (auto& p : adj[u]) {
                int v = p.first;
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    weight[v] = p.second;
                    depth[v] = depth[u] + 1;
                    pending.push_back(v);
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        for (int u = 0; u < n; u++) tout[u] = tin[u] + size[u] - 1;
        int LOG = 1;
        while ((1 << LOG) <= n) LOG++;
        vector<vector<int>> up(LOG, vector<int>(n, 0));
        for (int v = 0; v < n; v++) up[0][v] = parent[v] < 0 ? 0 : parent[v];
        for (int k = 1; k < LOG; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        vector<long long> bit(n + 1, 0);
        auto add = [&](int i, long long delta) {
            for (i++; i <= n; i += i & -i) bit[i] += delta;
        };
        auto rangeAdd = [&](int l, int r, long long delta) {
            add(l, delta);
            add(r + 1, -delta);
        };
        auto point = [&](int i) {
            long long s = 0;
            for (i++; i > 0; i -= i & -i) s += bit[i];
            return s;
        };
        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int k = 0; diff > 0; k++, diff >>= 1)
                if (diff & 1) a = up[k][a];
            if (a == b) return a;
            for (int k = LOG - 1; k >= 0; k--)
                if (up[k][a] != up[k][b]) { a = up[k][a]; b = up[k][b]; }
            return up[0][a];
        };
        for (int c = 0; c < n; c++) rangeAdd(tin[c], tout[c], weight[c]);
        long long total = 0;
        for (auto& q : queries) {
            if (q[0] == 1) {
                int x = q[1], y = q[2];
                int c = parent[x] == y ? x : y;
                rangeAdd(tin[c], tout[c], (long long)q[3] - weight[c]);
                weight[c] = q[3];
            } else {
                int top = lca(q[1], q[2]);
                total += point(tin[q[1]]) + point(tin[q[2]]) - 2 * point(tin[top]);
            }
        }
        return total;
    }
};
