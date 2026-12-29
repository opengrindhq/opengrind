class Solution {
    public int countTrue(String exp) {
        final long MOD = 1000000007L;
        int n = (exp.length() + 1) / 2;  // number of operands
        // trueWays[i][j]: groupings of operands i through j that are true. falseWays: those that are false.
        long[][] trueWays = new long[n][n];
        long[][] falseWays = new long[n][n];
        for (int i = 0; i < n; i++) {
            if (exp.charAt(2 * i) == 'T') trueWays[i][i] = 1;
            else falseWays[i][i] = 1;
        }
        for (int span = 2; span <= n; span++) {
            for (int i = 0; i + span - 1 < n; i++) {
                int j = i + span - 1;
                for (int k = i; k < j; k++) {
                    // The operator after operand k is evaluated last.
                    long leftTrue = trueWays[i][k], leftFalse = falseWays[i][k];
                    long rightTrue = trueWays[k + 1][j], rightFalse = falseWays[k + 1][j];
                    long both = leftTrue * rightTrue;
                    long onlyLeft = leftTrue * rightFalse;
                    long onlyRight = leftFalse * rightTrue;
                    long neither = leftFalse * rightFalse;
                    char op = exp.charAt(2 * k + 1);
                    long madeTrue, madeFalse;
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
        return (int) trueWays[0][n - 1];
    }
}
