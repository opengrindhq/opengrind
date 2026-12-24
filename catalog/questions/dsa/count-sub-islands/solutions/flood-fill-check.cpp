#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubIslands(vector<vector<int>>& grid1, vector<vector<int>>& grid2) {
        int m = grid2.size(), n = grid2[0].size();
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        int count = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool fresh = grid2[r][c] == 1 && !seen[r][c];
                if (!fresh) continue;
                // Walk the whole island with an explicit stack, so long islands don't exhaust the call stack.
                bool isSub = true;
                seen[r][c] = true;
                vector<pair<int, int>> stack = {{r, c}};
                while (!stack.empty()) {
                    int y = stack.back().first, x = stack.back().second;
                    stack.pop_back();
                    if (grid1[y][x] == 0) isSub = false;  // keep walking: the rest of the island still has to be marked
                    int dy[4] = {1, -1, 0, 0}, dx[4] = {0, 0, 1, -1};
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dy[k], nx = x + dx[k];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid2[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push_back({ny, nx});
                        }
                    }
                }
                if (isSub) count++;
            }
        }
        return count;
    }
};
