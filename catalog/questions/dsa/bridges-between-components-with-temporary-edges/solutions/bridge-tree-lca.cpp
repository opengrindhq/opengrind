#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxBridgesOnPath(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> tin(n, -1), low(n, 0), parent(n, -1), nextEdge(n, 0);
        vector<int> order;
        order.push_back(0);
        vector<bool> isBridge(n, false);
        tin[0] = low[0] = 0;
        int timer = 1;
        vector<int> dfs;
        dfs.push_back(0);
        while (!dfs.empty()) {
            int v = dfs.back();
            if (nextEdge[v] < (int)adj[v].size()) {
                int to = adj[v][nextEdge[v]++];
                if (to == parent[v]) continue;
                if (tin[to] == -1) {
                    parent[to] = v;
                    tin[to] = low[to] = timer++;
                    dfs.push_back(to);
                    order.push_back(to);
                } else {
                    low[v] = min(low[v], tin[to]);
                }
            } else {
                dfs.pop_back();
                if (parent[v] != -1) low[parent[v]] = min(low[parent[v]], low[v]);
            }
        }
        for (int v : order) {
            if (parent[v] != -1) isBridge[v] = low[v] > tin[parent[v]];
        }
        vector<int> comp(n, 0);
        int groups = 0;
        for (int v : order) {
            if (parent[v] == -1 || isBridge[v]) comp[v] = groups++;
            else comp[v] = comp[parent[v]];
        }
        vector<vector<int>> tree(groups);
        for (int v : order) {
            if (isBridge[v]) {
                int a = comp[parent[v]], b = comp[v];
                tree[a].push_back(b);
                tree[b].push_back(a);
            }
        }
        vector<int> depth(groups, 0), up0(groups, 0), bfs;
        vector<bool> seen(groups, false);
        bfs.push_back(0);
        seen[0] = true;
        for (size_t i = 0; i < bfs.size(); i++) {
            int x = bfs[i];
            for (int y : tree[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    depth[y] = depth[x] + 1;
                    up0[y] = x;
                    bfs.push_back(y);
                }
            }
        }
        int levels = 1;
        while ((1 << levels) <= groups) levels++;
        vector<vector<int>> up(levels, vector<int>(groups, 0));
        up[0] = up0;
        for (int k = 1; k < levels; k++)
            for (int x = 0; x < groups; x++) up[k][x] = up[k - 1][up[k - 1][x]];
        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int k = 0; diff > 0; k++, diff >>= 1)
                if (diff & 1) a = up[k][a];
            if (a == b) return a;
            for (int k = levels - 1; k >= 0; k--)
                if (up[k][a] != up[k][b]) { a = up[k][a]; b = up[k][b]; }
            return up[0][a];
        };
        auto dist = [&](int a, int b) { return depth[a] + depth[b] - 2 * depth[lca(a, b)]; };
        vector<int> answers;
        for (auto& qr : queries) {
            int a = comp[qr[0]], b = comp[qr[1]], c = comp[qr[2]], d = comp[qr[3]];
            int ab = dist(a, b), cd = dist(c, d);
            int ac = dist(a, c), bd = dist(b, d);
            int ad = dist(a, d), bc = dist(b, c);
            // Bridges on the path from C to D that also lie on the path from A to B stop being bridges.
            // Pair the four ends the other way: each shared bridge is in ab + cd twice, and in the shorter pairing not at all.
            int both = ab + cd;
            int straight = ac + bd, crossed = ad + bc;
            int shorter = min(straight, crossed);
            int saved = both - shorter;
            int overlap = max(0, saved) / 2;
            answers.push_back(cd - overlap);
        }
        return answers;
    }
};
