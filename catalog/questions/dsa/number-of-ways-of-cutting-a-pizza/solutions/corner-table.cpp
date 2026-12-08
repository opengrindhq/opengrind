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
        auto has = [&](int r1, int c1, int r2, int c2) {
            return prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1] > 0;
        };
        // dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
        vector<vector<vector<long long>>> dp(k + 1, vector<vector<long long>>(rows, vector<long long>(cols, 0)));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                dp[1][r][c] = has(r, c, rows, cols) ? 1 : 0;
        for (int p = 2; p <= k; p++)
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++) {
                    long long total = 0;
                    for (int x = r + 1; x < rows; x++)
                        if (has(r, c, x, cols)) total += dp[p - 1][x][c];
                    for (int y = c + 1; y < cols; y++)
                        if (has(r, c, rows, y)) total += dp[p - 1][r][y];
                    dp[p][r][c] = total % MOD;
                }
        return (int)dp[k][0][0];
    }
};
