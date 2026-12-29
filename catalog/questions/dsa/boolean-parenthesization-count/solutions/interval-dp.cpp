#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countTrue(string exp) {
        const long long MOD = 1000000007LL;
        int n = ((int)exp.size() + 1) / 2;  // number of operands
        // trueWays[i][j]: groupings of operands i through j that are true. falseWays: those that are false.
        vector<vector<long long>> trueWays(n, vector<long long>(n, 0));
        vector<vector<long long>> falseWays(n, vector<long long>(n, 0));
        for (int i = 0; i < n; i++) {
            if (exp[2 * i] == 'T') trueWays[i][i] = 1;
            else falseWays[i][i] = 1;
        }
        for (int span = 2; span <= n; span++) {
            for (int i = 0; i + span - 1 < n; i++) {
                int j = i + span - 1;
                for (int k = i; k < j; k++) {
                    // The operator after operand k is evaluated last.
                    long long leftTrue = trueWays[i][k], leftFalse = falseWays[i][k];
                    long long rightTrue = trueWays[k + 1][j], rightFalse = falseWays[k + 1][j];
                    long long both = leftTrue * rightTrue;
                    long long onlyLeft = leftTrue * rightFalse;
                    long long onlyRight = leftFalse * rightTrue;
                    long long neither = leftFalse * rightFalse;
                    char op = exp[2 * k + 1];
                    long long madeTrue, madeFalse;
                    if (op == '&') {
                        madeTrue = both;
                        madeFalse = onlyLeft + onlyRight + neither;
                    } else if (op == '|') {
                        madeTrue = both + onlyLeft + onlyRight;
                        madeFalse = neither;
                    } else {
                        madeTrue = onlyLeft + onlyRight;
                        madeFalse = both + neither;
                    }
                    trueWays[i][j] = (trueWays[i][j] + madeTrue) % MOD;
                    falseWays[i][j] = (falseWays[i][j] + madeFalse) % MOD;
                }
            }
        }
        return (int)trueWays[0][n - 1];
    }
};
