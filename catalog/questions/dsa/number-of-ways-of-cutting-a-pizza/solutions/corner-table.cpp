#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int ways(vector<string>& pizza, int k) {
        const long long MOD = 1000000007LL;
        int rows = pizza.size(), cols = pizza[0].size();
        // prefix[r][c] counts the apples in rows [0, r) and columns [0, c).
        vector<vector<int>> prefix(rows + 1, vector<int>(cols + 1, 0));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                prefix[r + 1][c + 1] = prefix[r][c + 1] + prefix[r + 1][c] - prefix[r][c] + (pizza[r][c] == 'A');
        // Apples in rows [r1, r2) and columns [c1, c2), from four boxes of prefix.
        auto apples = [&](int r1, int c1, int r2, int c2) {
            return prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1];
        };
        // dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
        vector<vector<vector<long long>>> dp(k + 1, vector<vector<long long>>(rows, vector<long long>(cols, 0)));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                int held = apples(r, c, rows, cols);
                dp[1][r][c] = held > 0 ? 1 : 0;
            }
        for (int p = 2; p <= k; p++)
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++) {
                    long long below = 0;  // ways that start with a horizontal cut
                    for (int x = r + 1; x < rows; x++)
                        if (apples(r, c, x, cols) > 0) below += dp[p - 1][x][c];
                    long long beside = 0;  // ways that start with a vertical cut
                    for (int y = c + 1; y < cols; y++)
                        if (apples(r, c, rows, y) > 0) beside += dp[p - 1][r][y];
                    long long total = below + beside;
                    dp[p][r][c] = total % MOD;
                }
        return (int)dp[k][0][0];
    }
};
