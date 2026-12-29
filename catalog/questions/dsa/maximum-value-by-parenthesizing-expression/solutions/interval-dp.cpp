#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxValue(string expression) {
        int len = (int)expression.size();
        int n = (len + 1) / 2;
        vector<long long> nums(n, 0);
        string ops;
        for (int c = 0; c < len; c++) {
            if (c % 2 == 0) nums[c / 2] = expression[c] - '0';
            else ops.push_back(expression[c]);
        }
        vector<vector<long long>> lo(n, vector<long long>(n, 0)), hi = lo;
        for (int d = 0; d < n; d++) lo[d][d] = hi[d][d] = nums[d];
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size <= n; i++) {
                int j = i + size - 1;
                long long low = 1LL << 62, high = -(1LL << 62);
                for (int k = i; k < j; k++) {
                    long long aLo = lo[i][k], aHi = hi[i][k];
                    long long bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                    char op = ops[k];
                    long long least, most;
                    if (op == '+') {
                        least = aLo + bLo;
                        most = aHi + bHi;
                    } else if (op == '-') {
                        least = aLo - bHi;
                        most = aHi - bLo;
                    } else {
                        auto products = minmax({aLo * bLo, aLo * bHi, aHi * bLo, aHi * bHi});
                        least = products.first;
                        most = products.second;
                    }
                    low = min(low, least);
                    high = max(high, most);
                }
                lo[i][j] = low;
                hi[i][j] = high;
            }
        }
        return hi[0][n - 1];
    }
};
