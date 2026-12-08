#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int detonationTime(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        queue<tuple<int, int, int>> q;
        int bombs = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 0) bombs++;
                if (grid[r][c] == 2) {
                    seen[r][c] = true;
                    q.push(make_tuple(r, c, 1));
                }
            }
        if (bombs == 0) return 0;
        int dr[] = {-1, 1, 0, 0};
        int dc[] = {0, 0, -1, 1};
        int last = 0, exploded = 0;
        while (!q.empty()) {
            tuple<int, int, int> cur = q.front();
            q.pop();
            int r = get<0>(cur), c = get<1>(cur), minute = get<2>(cur);
            exploded++;
            last = minute;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] == 1) {
                    seen[nr][nc] = true;
                    q.push(make_tuple(nr, nc, minute + 1));
                }
            }
        }
        return exploded == bombs ? last : -1;
    }
};
