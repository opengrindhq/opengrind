#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    int m = 0;
    vector<string> fine;
    vector<vector<bool>> seen;

    vector<pair<int, int>> flood(int si, int sj) {
        const int dx[] = {1, -1, 0, 0}, dy[] = {0, 0, 1, -1};
        seen[si][sj] = true;
        vector<pair<int, int>> filled = {{si, sj}};
        // The list grows while the loop walks it, so every square that joins has its own four sides looked at.
        for (size_t next = 0; next < filled.size(); next++) {
            auto [x, y] = filled[next];
            for (int d = 0; d < 4; d++) {
                int nx = x + dx[d], ny = y + dy[d];
                if (nx >= 0 && nx < m && ny >= 0 && ny < m && fine[nx][ny] == ' ' && !seen[nx][ny]) {
                    seen[nx][ny] = true;
                    filled.push_back({nx, ny});
                }
            }
        }
        return filled;
    }

public:
    int regionsBySlashes(vector<string>& grid) {
        int n = grid.size();
        m = 3 * n;
        // Each cell becomes a 3 by 3 block of small squares. A line fills one diagonal of its block with wall.
        fine.assign(m, string(m, ' '));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                char c = grid[i][j];
                if (c == ' ') continue;
                for (int k = 0; k < 3; k++) {
                    fine[3 * i + k][3 * j + (c == '/' ? 2 - k : k)] = c;
                }
            }
        }

        seen.assign(m, vector<bool>(m, false));
        int regions = 0;
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < m; sj++) {
                if (!seen[si][sj] && fine[si][sj] == ' ') {
                    regions++;
                    flood(si, sj);
                }
            }
        }
        return regions;
    }
};
