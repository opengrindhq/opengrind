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
        vector<int> pending = {0};
        while (!pending.empty()) {
            int u = pending.back();
            pending.pop_back();
            tin[u] = (int)order.size();
            order.push_back(u);
            for (auto& p : adj[u]) {
                int v = p.first;
                if (v != parent[u]) {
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
        auto point = [&](int i) {
            long long s = 0;
            for (i++; i > 0; i -= i & -i) s += bit[i];
            return s;
        };
        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int k = 0; diff > 0; k++, diff >>= 1) {
                int digit = diff & 1;
                if (digit) a = up[k][a];
            }
            if (a == b) return a;
            for (int j = LOG - 1; j >= 0; j--) {
                if (up[j][a] != up[j][b]) {
                    a = up[j][a];
                    b = up[j][b];
                }
            }
            return up[0][a];
        };
        for (int c = 0; c < n; c++) {
            add(tin[c], weight[c]);
            add(tout[c] + 1, -weight[c]);
        }
        long long total = 0;
        for (auto& q : queries) {
            int kind = q[0], x = q[1], y = q[2], w = q[3];
            if (kind == 1) {
                int child = parent[x] == y ? x : y;
                long long change = w - weight[child];
                weight[child] = w;
                add(tin[child], change);
                add(tout[child] + 1, -change);
            } else {
                int meet = lca(x, y);
                long long toX = point(tin[x]);
                long long toY = point(tin[y]);
                long long toMeet = point(tin[meet]);
                long long answer = toX + toY - 2 * toMeet;
                total += answer;
            }
        }
        return total;
    }
};
