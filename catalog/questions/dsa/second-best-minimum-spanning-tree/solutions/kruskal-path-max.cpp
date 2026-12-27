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
            for (auto& link : tree[x]) {
                int y = link.first, weight = link.second;
                if (!seen[y]) {
                    seen[y] = true;
                    up[y] = x;
                    pw[y] = weight;
                    depth[y] = depth[x] + 1;
                    stack.push_back(y);
                }
            }
        }
        int best = -1;
        for (auto& e : nonTree) {
            int a = e[0], b = e[1], added = e[2];
            int p = a, q = b, heaviest = -1, lighter = -1;
            while (p != q) {
                if (depth[p] < depth[q]) swap(p, q);
                int climber = p;
                int passed = pw[climber];
                if (passed > heaviest) {
                    lighter = heaviest;
                    heaviest = passed;
                } else if (passed < heaviest && passed > lighter) {
                    lighter = passed;
                }
                p = up[climber];
            }
            int dropped = heaviest < added ? heaviest : lighter;
            if (dropped >= 0) {
                int price = added - dropped;
                if (best < 0 || price < best) best = price;
            }
        }
        return best < 0 ? -1 : mst + best;
    }
};
