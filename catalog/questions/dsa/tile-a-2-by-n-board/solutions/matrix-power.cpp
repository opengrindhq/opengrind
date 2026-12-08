#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

class Solution {
public:
    int countTilings(long long n) {
        vector<vector<long long>> result = {{1, 0}, {0, 1}};
        vector<vector<long long>> base = {{1, 1}, {1, 0}};
        while (n > 0) {
            if (n & 1) {
                result = multiply(result, base);
            }
            base = multiply(base, base);
            n >>= 1;
        }
        return (int)result[0][0];
    }

private:
    vector<vector<long long>> multiply(const vector<vector<long long>>& x, const vector<vector<long long>>& y) {
        vector<vector<long long>> z(2, vector<long long>(2, 0));
        for (int i = 0; i < 2; i++) {
            for (int j = 0; j < 2; j++) {
                for (int k = 0; k < 2; k++) {
                    z[i][j] = (z[i][j] + x[i][k] * y[k][j]) % MOD;
                }
            }
        }
        return z;
    }
};
