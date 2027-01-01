#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathsWithMaxScore(vector<string>& board) {
        const long long MOD = 1000000007LL;
        int n = board.size();
        // One spare row and column of -1 and 0, so a cell on the edge needs no special case.
        // best: best score from S to each cell, -1 if none; ways: routes that reach that best score
        vector<vector<int>> best(n + 1, vector<int>(n + 1, -1));
        vector<vector<long long>> ways(n + 1, vector<long long>(n + 1, 0));
        best[n - 1][n - 1] = 0;
        ways[n - 1][n - 1] = 1;
        for (int r = n - 1; r >= 0; r--)
            for (int c = n - 1; c >= 0; c--) {
                char cell = board[r][c];
                if (cell == 'X' || (r == n - 1 && c == n - 1)) continue;
                int below = best[r + 1][c], right = best[r][c + 1], diagonal = best[r + 1][c + 1];
                int top = max(below, max(right, diagonal));
                if (top < 0) continue;
                int value = cell >= '1' && cell <= '9' ? cell - '0' : 0;
                long long fromBelow = below == top ? ways[r + 1][c] : 0;
                long long fromRight = right == top ? ways[r][c + 1] : 0;
                long long fromDiagonal = diagonal == top ? ways[r + 1][c + 1] : 0;
                best[r][c] = top + value;
                ways[r][c] = (fromBelow + fromRight + fromDiagonal) % MOD;
            }
        if (best[0][0] < 0) return {0, 0};
        return {best[0][0], (int)ways[0][0]};
    }
};
