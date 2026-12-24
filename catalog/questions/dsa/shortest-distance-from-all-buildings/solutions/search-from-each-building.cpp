#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> total(m, vector<int>(n, 0));  // the distances added up so far
        vector<vector<int>> reach(m, vector<int>(n, 0));  // how many buildings have reached the cell
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        vector<pair<int, int>> buildings;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) buildings.push_back({r, c});
            }
        }

        for (auto [br, bc] : buildings) {
            vector<vector<int>> dist(m, vector<int>(n, -1));
            dist[br][bc] = 0;
            vector<pair<int, int>> queue;
            queue.push_back({br, bc});
            size_t head = 0;
            while (head < queue.size()) {
                auto [x, y] = queue[head];
                head++;
                int steps = dist[x][y] + 1;
                for (int k = 0; k < 4; k++) {
                    int nx = x + dr[k], ny = y + dc[k];
                    if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                    if (grid[nx][ny] != 0 || dist[nx][ny] != -1) continue;
                    dist[nx][ny] = steps;
                    total[nx][ny] += steps;
                    reach[nx][ny]++;
                    queue.push_back({nx, ny});
                }
            }
        }

        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0 && reach[r][c] == (int)buildings.size()) {
                    if (best == -1 || total[r][c] < best) best = total[r][c];
                }
            }
        }
        return best;
    }
};
