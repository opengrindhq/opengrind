#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minJourney(vector<vector<char>>& grid) {
        int n = grid.size(), m = grid[0].size();
        int sr = 0, sc = 0, pr = 0, pc = 0, er = 0, ec = 0;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
                else if (grid[r][c] == 'P') { pr = r; pc = c; }
                else if (grid[r][c] == 'D') { er = r; ec = c; }
            }
        // Leg one: fewest steps from S to P in four directions.
        vector<vector<int>> dist(n, vector<int>(m, -1));
        dist[sr][sc] = 0;
        queue<pair<int, int>> q;
        q.push({sr, sc});
        int dirs[4][2] = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            int r = cur.first, c = cur.second;
            for (auto &d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] < 0 && grid[nr][nc] != '#') {
                    dist[nr][nc] = dist[r][c] + 1;
                    q.push({nr, nc});
                }
            }
        }
        if (dist[pr][pc] < 0) return -1;
        // Leg two: mark the cells reachable from P going only down or right.
        vector<vector<bool>> reach(n, vector<bool>(m, false));
        for (int r = pr; r < n; r++)
            for (int c = pc; c < m; c++) {
                if (grid[r][c] == '#') continue;
                if (r == pr && c == pc) reach[r][c] = true;
                else reach[r][c] = (r > pr && reach[r - 1][c]) || (c > pc && reach[r][c - 1]);
            }
        if (!reach[er][ec]) return -1;
        return dist[pr][pc] + (er - pr) + (ec - pc);
    }
};
