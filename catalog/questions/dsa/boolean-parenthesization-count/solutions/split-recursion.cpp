#include <string>
#include <utility>
using namespace std;

class Solution {
    static constexpr long long MOD = 1000000007LL;

    // How many groupings of operands i through j are true, and how many are false.
    pair<long long, long long> ways(const string& exp, int i, int j) {
        if (i == j) {
            if (exp[2 * i] == 'T') return {1, 0};
            return {0, 1};
        }
        long long trueWays = 0, falseWays = 0;
        for (int k = i; k < j; k++) {
            // The operator after operand k is evaluated last.
            auto [leftTrue, leftFalse] = ways(exp, i, k);
            auto [rightTrue, rightFalse] = ways(exp, k + 1, j);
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
            trueWays = (trueWays + madeTrue) % MOD;
            falseWays = (falseWays + madeFalse) % MOD;
        }
        return {trueWays, falseWays};
    }

public:
    int countTrue(string exp) {
        int n = ((int)exp.size() + 1) / 2;  // number of operands
        return (int)ways(exp, 0, n - 1).first;
    }
};
