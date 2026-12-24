#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countBattleships(vector<vector<char>>& board) {
        int rows = board.size(), cols = board[0].size(), count = 0;
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        int dy[4] = {1, -1, 0, 0};
        int dx[4] = {0, 0, 1, -1};
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (board[r][c] != 'X' || seen[r][c]) continue;
                count++;
                seen[r][c] = true;
                vector<pair<int, int>> stack = {make_pair(r, c)};
                while (!stack.empty()) {
                    int y = stack.back().first, x = stack.back().second;
                    stack.pop_back();
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dy[k], nx = x + dx[k];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && board[ny][nx] == 'X' && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push_back(make_pair(ny, nx));
                        }
                    }
                }
            }
        }
        return count;
    }
};
