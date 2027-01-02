#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int tilingRectangle(int n, int m) {
        vector<vector<int>> empty(n, vector<int>(m, 0));  // the last row is the lowest, and 0 is an empty cell
        best = n * m + 1;
        search(n, m, empty, 0);
        return best;
    }

private:
    int best = 0;

    void search(int n, int m, const vector<vector<int>>& board, int count) {
        int r = n - 1;
        int c = 0;
        while (r >= 0 && board[r][c] != 0) {
            c++;
            if (c == m) {
                c = 0;
                r--;
            }
        }
        if (r < 0) {
            best = min(best, count);
            return;
        }
        int run = 0;
        while (c + run < m && board[r][c + run] == 0) {
            run++;
        }
        for (int side = min(run, r + 1); side >= 1; side--) {
            vector<vector<int>> after = board;
            for (int i = r - side + 1; i <= r; i++) {
                for (int j = c; j < c + side; j++) after[i][j] = count + 1;
            }
            search(n, m, after, count + 1);
        }
    }
};
