#include <vector>
using namespace std;

class Solution {
public:
    int countGreatArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        int size = m + 1;
        vector<vector<long long>> c(size + 1, vector<long long>(size + 1, 0));
        for (int i = 0; i <= size; i++) {
            c[i][0] = 1;
            for (int j = 1; j <= i; j++) c[i][j] = (c[i - 1][j - 1] + c[i - 1][j]) % MOD;
        }
        auto binom = [&](int a, int b) -> long long { return (b < 0 || b > a) ? 0 : c[a][b]; };
        auto matMul = [&](const vector<vector<long long>>& a, const vector<vector<long long>>& b) {
            vector<vector<long long>> res(size, vector<long long>(size, 0));
            for (int i = 0; i < size; i++)
                for (int mid = 0; mid < size; mid++)
                    for (int j = 0; j < size; j++)
                        res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
            return res;
        };
        vector<vector<long long>> base(size, vector<long long>(size, 0));
        for (int r = 0; r < size; r++)
            for (int q = 0; q < size; q++)
                base[r][q] = binom(r, k) * binom(m - r, q - k) % MOD;
        vector<long long> ways(size, 1);
        for (int steps = n - 1; steps > 0; steps >>= 1) {
            if (steps & 1) {
                vector<long long> next(size, 0);
                for (int i = 0; i < size; i++)
                    for (int j = 0; j < size; j++)
                        next[i] = (next[i] + base[i][j] * ways[j]) % MOD;
                ways = next;
            }
            base = matMul(base, base);
        }
        long long ans = 0;
        for (int p = 0; p < size; p++) ans = (ans + binom(m, p) * ways[p]) % MOD;
        return (int)ans;
    }
};
