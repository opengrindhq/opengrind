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
        for (int i = 0; i < len; i++) {
            if (i % 2 == 0) nums[i / 2] = expression[i] - '0';
            else ops.push_back(expression[i]);
        }
        vector<vector<long long>> lo(n, vector<long long>(n, 0)), hi = lo;
        for (int i = 0; i < n; i++) lo[i][i] = hi[i][i] = nums[i];
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size <= n; i++) {
                int j = i + size - 1;
                long long low = 1LL << 62, high = -(1LL << 62);
                for (int k = i; k < j; k++) {
                    long long aLo = lo[i][k], aHi = hi[i][k];
                    long long bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                    char op = ops[k];
                    vector<long long> c;
                    if (op == '+') c = {aLo + bLo, aHi + bHi};
                    else if (op == '-') c = {aLo - bHi, aHi - bLo};
                    else c = {aLo * bLo, aLo * bHi, aHi * bLo, aHi * bHi};
                    for (long long v : c) {
                        low = min(low, v);
                        high = max(high, v);
                    }
                }
                lo[i][j] = low;
                hi[i][j] = high;
            }
        }
        return hi[0][n - 1];
    }
};
