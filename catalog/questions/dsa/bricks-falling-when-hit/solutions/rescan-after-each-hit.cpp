#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> hitBricks(vector<vector<int>>& grid, vector<vector<int>>& hits) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> board = grid;
        vector<int> result;
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        for (auto& hit : hits) {
            int r = hit[0], c = hit[1];
            if (board[r][c] == 0) {
                result.push_back(0);
                continue;
            }
            board[r][c] = 0;

            // Search from every brick in the top row. What the search reaches is held.
            vector<vector<bool>> held(rows, vector<bool>(cols, false));
            queue<pair<int, int>> queue;
            for (int col = 0; col < cols; col++) {
                if (board[0][col] == 1) {
                    held[0][col] = true;
                    queue.push({0, col});
                }
            }
            while (!queue.empty()) {
                auto [x, y] = queue.front();
                queue.pop();
                for (int k = 0; k < 4; k++) {
                    int nx = x + dr[k], ny = y + dc[k];
                    if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && board[nx][ny] == 1 && !held[nx][ny]) {
                        held[nx][ny] = true;
                        queue.push({nx, ny});
                    }
                }
            }

            // Every other brick falls, and leaves the board.
            int fallen = 0;
            for (int x = 0; x < rows; x++) {
                for (int y = 0; y < cols; y++) {
                    if (board[x][y] == 1 && !held[x][y]) {
                        board[x][y] = 0;
                        fallen++;
                    }
                }
            }
            result.push_back(fallen);
        }
        return result;
    }
};
