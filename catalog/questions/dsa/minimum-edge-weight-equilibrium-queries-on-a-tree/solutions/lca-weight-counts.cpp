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
        vector<vector<int>> up(log, vector<int>(n));
        up[0] = parent;
        for (int j = 1; j < log; j++)
            for (int v = 0; v < n; v++) up[j][v] = up[j - 1][up[j - 1][v]];

        auto lca = [&](int a, int b) {
            if (depth[a] < depth[b]) swap(a, b);
            int diff = depth[a] - depth[b];
            for (int j = 0; diff; j++, diff >>= 1)
                if (diff & 1) a = up[j][a];
            if (a == b) return a;
            for (int j = log - 1; j >= 0; j--)
                if (up[j][a] != up[j][b]) {
                    a = up[j][a];
                    b = up[j][b];
                }
            return up[0][a];
        };

        vector<int> answers;
        for (auto& q : queries) {
            int a = q[0], b = q[1];
            int top = lca(a, b);
            int length = depth[a] + depth[b] - 2 * depth[top];
            int best = 0;
            for (int w = 1; w <= 26; w++)
                best = max(best, cnt[a][w] + cnt[b][w] - 2 * cnt[top][w]);
            answers.push_back(length - best);
        }
        return answers;
    }
};
