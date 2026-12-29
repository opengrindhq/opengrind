class Solution {
    private static final long MOD = 1000000007L;

    public int countTrue(String exp) {
        int n = (exp.length() + 1) / 2;  // number of operands
        return (int) ways(exp, 0, n - 1)[0];
    }

    // How many groupings of operands i through j are true, and how many are false.
    private long[] ways(String exp, int i, int j) {
        if (i == j) return exp.charAt(2 * i) == 'T' ? new long[]{1, 0} : new long[]{0, 1};
        long trueWays = 0, falseWays = 0;
        for (int k = i; k < j; k++) {
            // The operator after operand k is evaluated last.
            long[] left = ways(exp, i, k);
            long[] right = ways(exp, k + 1, j);
            long leftTrue = left[0], leftFalse = left[1];
            long rightTrue = right[0], rightFalse = right[1];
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
            trueWays = (trueWays + madeTrue) % MOD;
            falseWays = (falseWays + madeFalse) % MOD;
        }
        return new long[]{trueWays, falseWays};
    }
}
