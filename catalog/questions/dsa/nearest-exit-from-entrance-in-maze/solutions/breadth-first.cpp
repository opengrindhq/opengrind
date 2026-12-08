#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int nearestExit(vector<vector<char>>& maze, vector<int>& entrance) {
        int rows = maze.size(), cols = maze[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        // Each queue entry is {row, col, steps}.
        queue<vector<int>> q;
        seen[entrance[0]][entrance[1]] = true;
        q.push({entrance[0], entrance[1], 0});
        while (!q.empty()) {
            vector<int> cur = q.front();
            q.pop();
            int r = cur[0], c = cur[1], steps = cur[2];
            // The entrance is at distance 0 and does not count as an exit.
            if (steps > 0 && (r == 0 || r == rows - 1 || c == 0 || c == cols - 1)) {
                return steps;
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && maze[nr][nc] == '.') {
                    seen[nr][nc] = true;
                    q.push({nr, nc, steps + 1});
                }
            }
        }
        return -1;
    }
};
