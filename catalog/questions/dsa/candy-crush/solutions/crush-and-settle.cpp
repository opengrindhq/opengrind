#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> candyCrush(vector<vector<int>>& board) {
        int m = board.size(), n = board[0].size();
        vector<vector<int>> grid = board;
        while (true) {
            vector<vector<bool>> marked(m, vector<bool>(n, false));
            bool any = false;
            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    int v = grid[i][j];
                    if (v == 0) continue;
                    if (j + 2 < n && grid[i][j + 1] == v && grid[i][j + 2] == v) {
                        marked[i][j] = marked[i][j + 1] = marked[i][j + 2] = true;
                        any = true;
                    }
                    if (i + 2 < m && grid[i + 1][j] == v && grid[i + 2][j] == v) {
                        marked[i][j] = marked[i + 1][j] = marked[i + 2][j] = true;
                        any = true;
                    }
                }
            }
            if (!any) return grid;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (marked[i][j]) grid[i][j] = 0;
            // Pack each column's candies to the bottom, reading from the bottom up.
            for (int j = 0; j < n; j++) {
                int write = m - 1;
                for (int i = m - 1; i >= 0; i--) {
                    if (grid[i][j] != 0) {
                        grid[write][j] = grid[i][j];
                        write--;
                    }
                }
                for (int i = write; i >= 0; i--) grid[i][j] = 0;
            }
        }
    }
};
