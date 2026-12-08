#include <queue>
#include <vector>
using namespace std;

class Solution {
    struct Cell {
        int r, c, t;
    };

public:
    int orangesRotting(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> g = grid;
        queue<Cell> q;
        int fresh = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (g[r][c] == 2) q.push({r, c, 0});
                else if (g[r][c] == 1) fresh++;
            }
        }
        int minutes = 0;
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        while (!q.empty()) {
            Cell cur = q.front();
            q.pop();
            minutes = max(minutes, cur.t);
            for (int d = 0; d < 4; d++) {
                int nr = cur.r + dr[d], nc = cur.c + dc[d];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && g[nr][nc] == 1) {
                    g[nr][nc] = 2;
                    fresh--;
                    q.push({nr, nc, cur.t + 1});
                }
            }
        }
        return fresh == 0 ? minutes : -1;
    }
};
