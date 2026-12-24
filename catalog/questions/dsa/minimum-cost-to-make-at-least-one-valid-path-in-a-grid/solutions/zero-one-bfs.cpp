#include <vector>
#include <deque>
#include <array>

using namespace std;

class Solution {
public:
    int minCost(vector<vector<int>>& grid) {
        int m = grid.size();
        int n = grid[0].size();
        const int INF = 1e9;
        vector<vector<int>> dist(m, vector<int>(n, INF));
        dist[0][0] = 0;
        deque<array<int, 3>> q;  // cost, row, column
        q.push_back({0, 0, 0});

        int dr[4] = {0, 0, 1, -1};
        int dc[4] = {1, -1, 0, 0};

        while (!q.empty()) {
            auto [cost, r, c] = q.front();
            q.pop_front();
            if (r == m - 1 && c == n - 1) {
                return cost;
            }

            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d];
                int nc = c + dc[d];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                    int weight = (grid[r][c] == d + 1) ? 0 : 1;
                    int newCost = cost + weight;
                    if (newCost < dist[nr][nc]) {
                        dist[nr][nc] = newCost;
                        if (weight == 0) {
                            q.push_front({newCost, nr, nc});
                        } else {
                            q.push_back({newCost, nr, nc});
                        }
                    }
                }
            }
        }
        return dist[m - 1][n - 1];
    }
};
