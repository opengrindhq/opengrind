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
        const long long unreachable = numeric_limits<long long>::max();

        // Total weight of a spanning tree that leaves out `skip`, and that starts with `first` if given.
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
            long long total = 0;
            int used = 0;
            if (first >= 0) {
                parent[find(edges[first][0])] = find(edges[first][1]);
                total += edges[first][2];
                used++;
            }
            for (int i : order) {
                if (i == skip || i == first) {
                    continue;
                }
                int ra = find(edges[i][0]), rb = find(edges[i][1]);
                if (ra != rb) {
                    parent[ra] = rb;
                    total += edges[i][2];
                    used++;
                }
            }
            return used == n - 1 ? total : unreachable;
        };

        long long base = cheapest(-1, -1);
        vector<int> critical, pseudo;
        for (int i = 0; i < m; i++) {
            if (cheapest(i, -1) > base) {
                critical.push_back(i);
            } else if (cheapest(-1, i) == base) {
                pseudo.push_back(i);
            }
        }
        return {critical, pseudo};
    }
};
