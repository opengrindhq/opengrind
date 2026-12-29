#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> constructProductMatrix(vector<vector<int>>& grid) {
        const long long MOD = 12345;
        int n = grid.size(), m = grid[0].size();
        int size = n * m;

        vector<long long> flat;
        for (auto& row : grid)
            for (int v : row) flat.push_back(v % MOD);

        vector<vector<int>> answer(n, vector<int>(m));
        for (int k = 0; k < size; k++) {
            int r = k / m, c = k % m;
            long long product = 1;
            for (int j = 0; j < size; j++)
                if (j != k) product = product * flat[j] % MOD;
            answer[r][c] = (int)product;
        }
        return answer;
    }
};
