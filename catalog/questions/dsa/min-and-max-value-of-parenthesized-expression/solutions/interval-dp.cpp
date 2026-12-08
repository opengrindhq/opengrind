#include <algorithm>
#include <initializer_list>
#include <limits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minAndMax(string exp) {
        int n = (exp.size() + 1) / 2;
        vector<vector<long long>> low(n, vector<long long>(n, 0)), high(n, vector<long long>(n, 0));
        for (int i = 0; i < n; i++) low[i][i] = high[i][i] = exp[2 * i] - '0';
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                long long lo = numeric_limits<long long>::max();
                long long hi = numeric_limits<long long>::min();
                for (int k = i; k < j; k++) {
                    char op = exp[2 * k + 1];
                    for (long long a : {low[i][k], high[i][k]})
                        for (long long b : {low[k + 1][j], high[k + 1][j]}) {
                            long long v = op == '+' ? a + b : a * b;
                            lo = min(lo, v);
                            hi = max(hi, v);
                        }
                }
                low[i][j] = lo;
                high[i][j] = hi;
            }
        }
        return {low[0][n - 1], high[0][n - 1]};
    }
};
