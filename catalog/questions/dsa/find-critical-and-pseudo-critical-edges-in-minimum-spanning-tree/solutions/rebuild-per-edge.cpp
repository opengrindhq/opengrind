#include <algorithm>
#include <limits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findCriticalAndPseudoCriticalEdges(int n, vector<vector<int>>& edges) {
        int m = edges.size();
        vector<int> order(m);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return edges[x][2] < edges[y][2]; });

        // The edges of a cheapest tree that leaves out `skip`, and that starts with `first` if given.
        auto cheapest = [&](int skip, int first) {
            vector<int> parent(n);
            iota(parent.begin(), parent.end(), 0);
            auto find = [&](int x) {
                while (parent[x] != x) {
                    parent[x] = parent[parent[x]];
                    x = parent[x];
                }
                return x;
            };
            vector<vector<int>> kept;
            if (first >= 0) {
                parent[find(edges[first][0])] = find(edges[first][1]);
                kept.push_back(edges[first]);
            }
            for (int i : order) {
                if (i == skip || i == first) {
                    continue;
                }
                int ra = find(edges[i][0]), rb = find(edges[i][1]);
                if (ra != rb) {
                    parent[ra] = rb;
                    kept.push_back(edges[i]);
                }
            }
            return kept;
        };

        // Fewer than n - 1 edges can't connect every vertex, so that is no tree at all.
        auto weight = [&](const vector<vector<int>>& tree) {
            if ((int)tree.size() < n - 1) {
                return numeric_limits<long long>::max();
            }
            long long sum = 0;
            for (const auto& edge : tree) {
                sum += edge[2];
            }
            return sum;
        };

        long long base = weight(cheapest(-1, -1));
        vector<int> critical, pseudo;
        for (int i = 0; i < m; i++) {
            auto without = cheapest(i, -1);
            long long weightWithout = weight(without);
            if (weightWithout > base) {
                critical.push_back(i);
                continue;
            }
            auto forced = cheapest(-1, i);
            long long weightForced = weight(forced);
            if (weightForced == base) {
                pseudo.push_back(i);
            }
        }
        return {critical, pseudo};
    }
};
