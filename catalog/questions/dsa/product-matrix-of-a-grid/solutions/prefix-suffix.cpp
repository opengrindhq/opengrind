#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> constructProductMatrix(vector<vector<int>>& grid) {
        const long long MOD = 12345;
        int n = grid.size(), m = grid[0].size();
        int total = n * m;

        vector<long long> flat(total);
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++)
                flat[r * m + c] = grid[r][c] % MOD;

        vector<long long> prefix(total + 1, 1), suffix(total + 1, 1);
        for (int k = 0; k < total; k++)
            prefix[k + 1] = prefix[k] * flat[k] % MOD;
        for (int k = total - 1; k >= 0; k--)
            suffix[k] = suffix[k + 1] * flat[k] % MOD;

        vector<vector<int>> answer(n, vector<int>(m));
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++) {
                int k = r * m + c;
                answer[r][c] = (int)(prefix[k] * suffix[k + 1] % MOD);
            }
        return answer;
    }
};
