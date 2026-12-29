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

        // prefix[k] is the product of the k values before position k, modulo MOD.
        vector<long long> prefix(size + 1, 1);
        for (int i = 0; i < size; i++) {
            int end = i + 1;
            long long left = prefix[i] * flat[i];
            prefix[end] = left % MOD;
        }

        // suffix[k] is the product of the values from position k to the end, modulo MOD.
        vector<long long> suffix(size + 1, 1);
        for (int j = size - 1; j >= 0; j--) {
            int start = j + 1;
            long long right = suffix[start] * flat[j];
            suffix[j] = right % MOD;
        }

        vector<vector<int>> answer(n, vector<int>(m));
        for (int k = 0; k < size; k++) {
            int r = k / m, c = k % m;
            long long before = prefix[k], after = suffix[k + 1];
            long long product = before * after;
            answer[r][c] = (int)(product % MOD);
        }
        return answer;
    }
};
