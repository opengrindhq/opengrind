#include <algorithm>
#include <limits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minAndMax(string exp) {
        int n = (exp.size() + 1) / 2;
        vector<vector<long long>> low(n, vector<long long>(n, 0)), high(n, vector<long long>(n, 0));
        for (int d = 0; d < n; d++) low[d][d] = high[d][d] = exp[2 * d] - '0';
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size - 1 < n; i++) {
                int j = i + size - 1;
                long long least = numeric_limits<long long>::max();
                long long greatest = numeric_limits<long long>::min();
                for (int k = i; k < j; k++) {
                    char op = exp[2 * k + 1];
                    long long leftLow = low[i][k], leftHigh = high[i][k];
                    long long rightLow = low[k + 1][j], rightHigh = high[k + 1][j];
                    vector<long long> values;
                    for (long long a : {leftLow, leftHigh})
                        for (long long b : {rightLow, rightHigh})
                            values.push_back(op == '+' ? a + b : a * b);
                    long long splitLow = *min_element(values.begin(), values.end());
                    long long splitHigh = *max_element(values.begin(), values.end());
                    least = min(least, splitLow);
                    greatest = max(greatest, splitHigh);
                }
                low[i][j] = least;
                high[i][j] = greatest;
            }
        }
        return {low[0][n - 1], high[0][n - 1]};
    }
};
