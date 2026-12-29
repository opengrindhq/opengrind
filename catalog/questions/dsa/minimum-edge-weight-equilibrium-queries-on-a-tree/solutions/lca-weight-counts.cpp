#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minOperationsQueries(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        int log = 1;
        while ((1 << log) < n) log++;
        vector<int> depth(n, 0), parent(n, 0), order;
        // cnt[v][w] is how many edges of weight w lie between the root and v.
        vector<array<int, 27>> cnt(n);
        vector<char> seen(n, 0);
        seen[0] = 1;
        order.push_back(0);
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (auto [u, w] : adj[v]) {
                if (seen[u]) continue;
                seen[u] = 1;
                parent[u] = v;
                depth[u] = depth[v] + 1;
                cnt[u] = cnt[v];
                cnt[u][w]++;
                order.push_back(u);
            }
        }
        // up[j][v] is the node 2^j edges above v. A jump past the root stays on the root.
        vector<vector<int>> up(log, vector<int>(n));
        up[0] = parent;
        for (int j = 1; j < log; j++)
            for (int v = 0; v < n; v++) up[j][v] = up[j - 1][up[j - 1][v]];

        auto lca = [&](int x, int y) {
            if (depth[x] < depth[y]) swap(x, y);
            int gap = depth[x] - depth[y];
            for (int j = 0; gap; j++, gap >>= 1)
                if (gap & 1) x = up[j][x];
            if (x == y) return x;
            for (int j = log - 1; j >= 0; j--) {
                int toX = up[j][x], toY = up[j][y];
                if (toX != toY) {
                    x = toX;
                    y = toY;
                }
            }
            return parent[x];
        };

        vector<int> answers;
        for (auto& q : queries) {
            int a = q[0], b = q[1];
            int top = lca(a, b);
            int length = depth[a] + depth[b] - 2 * depth[top];
            int best = 0;
            for (int w = 1; w <= 26; w++) {
                // The edges above the top node are in both cnt[a] and cnt[b], so cnt[top] is taken away twice.
                int onPath = cnt[a][w] + cnt[b][w] - 2 * cnt[top][w];
                best = max(best, onPath);
            }
            int changes = length - best;
            answers.push_back(changes);
        }
        return answers;
    }
};
