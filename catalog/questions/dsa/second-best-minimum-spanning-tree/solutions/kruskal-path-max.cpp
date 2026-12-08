#include <algorithm>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int secondBestMst(int n, vector<vector<int>>& edges) {
        vector<int> order(edges.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return edges[a][2] < edges[b][2]; });
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        int mst = 0;
        vector<vector<pair<int, int>>> tree(n);
        vector<vector<int>> nonTree;
        for (int i : order) {
            int u = edges[i][0], v = edges[i][1], w = edges[i][2];
            int ru = u, rv = v;
            while (parent[ru] != ru) ru = parent[ru];
            while (parent[rv] != rv) rv = parent[rv];
            if (ru != rv) {
                parent[ru] = rv;
                mst += w;
                tree[u].push_back({v, w});
                tree[v].push_back({u, w});
            } else {
                nonTree.push_back({u, v, w});
            }
        }
        vector<int> up(n, -1), pw(n, 0), depth(n, 0);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int x = stack.back();
            stack.pop_back();
            for (auto& p : tree[x]) {
                int y = p.first, w = p.second;
                if (!seen[y]) {
                    seen[y] = true;
                    up[y] = x;
                    pw[y] = w;
                    depth[y] = depth[x] + 1;
                    stack.push_back(y);
                }
            }
        }
        int best = -1;
        for (auto& f : nonTree) {
            int u = f[0], v = f[1], top1 = -1, top2 = -1;
            while (u != v) {
                if (depth[u] < depth[v]) swap(u, v);
                int x = pw[u];
                if (x > top1) { top2 = top1; top1 = x; }
                else if (x < top1 && x > top2) top2 = x;
                u = up[u];
            }
            int drop = top1 < f[2] ? top1 : top2;
            if (drop >= 0 && (best < 0 || f[2] - drop < best)) best = f[2] - drop;
        }
        return best < 0 ? -1 : mst + best;
    }
};
