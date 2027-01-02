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
            int steps = dist[r][c] + 1;  // what a neighbour reached from here gets
            for (auto &d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] < 0 && grid[nr][nc] != '#') {
                    dist[nr][nc] = steps;
                    q.push({nr, nc});
                }
            }
        }
        if (dist[pr][pc] < 0) return -1;
        // Leg two: mark the cells reachable from P going only down or right.
        vector<vector<bool>> reach(n, vector<bool>(m, false));
        for (int row = pr; row < n; row++)
            for (int col = pc; col < m; col++) {
                if (grid[row][col] == '#') continue;
                if (row == pr && col == pc) {
                    reach[row][col] = true;
                } else {
                    bool fromAbove = row > pr && reach[row - 1][col];
                    bool fromLeft = col > pc && reach[row][col - 1];
                    reach[row][col] = fromAbove || fromLeft;
                }
            }
        if (!reach[er][ec]) return -1;
        // Every route down and right from P to D has this same length.
        int first = dist[pr][pc];
        int second = (er - pr) + (ec - pc);
        return first + second;
    }
};
