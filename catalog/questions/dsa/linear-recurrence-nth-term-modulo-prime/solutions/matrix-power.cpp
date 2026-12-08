#include <vector>
using namespace std;

class Solution {
public:
    static const long long MOD = 1000000007LL;

    vector<vector<long long>> mul(const vector<vector<long long>>& x, const vector<vector<long long>>& y) {
        vector<vector<long long>> r(2, vector<long long>(2, 0));
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
                r[i][j] = (x[i][0] * y[0][j] + x[i][1] * y[1][j]) % MOD;
        return r;
    }

    int nthTerm(int n) {
        vector<vector<long long>> result = {{1, 0}, {0, 1}};
        vector<vector<long long>> base = {{2, 3}, {1, 0}};
        long long e = n - 1;
        while (e > 0) {
            if (e % 2 == 1) result = mul(result, base);
            base = mul(base, base);
            e /= 2;
        }
        return (int)((result[0][0] + result[0][1]) % MOD);
    }
};
