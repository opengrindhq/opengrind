#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int closedIsland(vector<vector<int>>& grid) {
        int rows = grid.size();
        int cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        int count = 0;
        const int dy[4] = {-1, 1, 0, 0};
        const int dx[4] = {0, 0, -1, 1};

        auto flood = [&](int r0, int c0) {
            seen[r0][c0] = true;
            vector<pair<int, int>> stack = {make_pair(r0, c0)};
            while (!stack.empty()) {
                int y = stack.back().first, x = stack.back().second;
                stack.pop_back();
                // Land on one of its four sides that has no mark yet is part of the same island.
                vector<pair<int, int>> joined;
                for (int k = 0; k < 4; k++) {
                    int ny = y + dy[k], nx = x + dx[k];
                    if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 0 && !seen[ny][nx]) {
                        joined.push_back(make_pair(ny, nx));
                    }
                }
                for (const pair<int, int>& cell : joined) {
                    seen[cell.first][cell.second] = true;
                    stack.push_back(cell);
                }
            }
        };

        // An island that touches the edge is never closed, so mark all of those first.
        for (int r = 0; r < rows; r++) {
            for (int c : {0, cols - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }
        for (int c = 0; c < cols; c++) {
            for (int r : {0, rows - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }

        // Whatever land is still unmarked is closed: one flood per island.
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 0 && !seen[r][c]) {
                    count++;
                    flood(r, c);
                }
            }
        }
        return count;
    }
};
