#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    // Fewest knight moves from (sx, sy) to every cell, stored as row * 50 + column.
    vector<int> knightDistances(int sx, int sy) {
        vector<int> dist(2500, -1);
        int dx[8] = {1, 2, 2, 1, -1, -2, -2, -1};
        int dy[8] = {2, 1, -1, -2, -2, -1, 1, 2};
        queue<int> q;
        dist[sx * 50 + sy] = 0;
        q.push(sx * 50 + sy);
        while (!q.empty()) {
            int cur = q.front();
            q.pop();
            int x = cur / 50, y = cur % 50;
            for (int k = 0; k < 8; k++) {
                int nx = x + dx[k], ny = y + dy[k];
                if (nx >= 0 && nx < 50 && ny >= 0 && ny < 50 && dist[nx * 50 + ny] < 0) {
                    dist[nx * 50 + ny] = dist[cur] + 1;
                    q.push(nx * 50 + ny);
                }
            }
        }
        return dist;
    }

    int maxMoves(int kx, int ky, vector<vector<int>>& positions) {
        int n = positions.size();
        vector<pair<int, int>> nodes;
        nodes.push_back({kx, ky});
        for (auto& p : positions) nodes.push_back({p[0], p[1]});
        vector<vector<int>> cost(n + 1, vector<int>(n + 1));
        for (int a = 0; a <= n; a++) {
            vector<int> d = knightDistances(nodes[a].first, nodes[a].second);
            for (int b = 0; b <= n; b++) cost[a][b] = d[nodes[b].first * 50 + nodes[b].second];
        }
        int full = (1 << n) - 1;
        vector<vector<int>> value(1 << n);
        value[0].assign(n + 1, 0);
        for (int mask = 1; mask <= full; mask++) {
            bool adaTurn = (n - __builtin_popcount(mask)) % 2 == 0;
            value[mask].assign(n + 1, 0);
            for (int pos = 0; pos <= n; pos++) {
                if (pos > 0 && ((mask >> (pos - 1)) & 1)) continue;
                bool found = false;
                int best = 0;
                for (int j = 0; j < n; j++) {
                    if (!((mask >> j) & 1)) continue;
                    int v = cost[pos][j + 1] + value[mask ^ (1 << j)][j + 1];
                    if (!found || (adaTurn ? v > best : v < best)) {
                        best = v;
                        found = true;
                    }
                }
                value[mask][pos] = best;
            }
        }
        return value[full][0];
    }
};
