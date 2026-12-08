class Solution {
    public long maxValue(String expression) {
        int len = expression.length();
        int n = (len + 1) / 2;
        long[] nums = new long[n];
        char[] ops = new char[Math.max(0, n - 1)];
        for (int i = 0; i < len; i++) {
            if (i % 2 == 0) nums[i / 2] = expression.charAt(i) - '0';
            else ops[i / 2] = expression.charAt(i);
        }
        long[][] lo = new long[n][n];
        long[][] hi = new long[n][n];
        for (int i = 0; i < n; i++) lo[i][i] = hi[i][i] = nums[i];
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size <= n; i++) {
                int j = i + size - 1;
                long low = Long.MAX_VALUE, high = Long.MIN_VALUE;
                for (int k = i; k < j; k++) {
                    long aLo = lo[i][k], aHi = hi[i][k];
                    long bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                    char op = ops[k];
                    long[] c;
                    if (op == '+') c = new long[]{aLo + bLo, aHi + bHi};
                    else if (op == '-') c = new long[]{aLo - bHi, aHi - bLo};
                    else c = new long[]{aLo * bLo, aLo * bHi, aHi * bLo, aHi * bHi};
                    for (long v : c) {
                        low = Math.min(low, v);
                        high = Math.max(high, v);
                    }
                }
                lo[i][j] = low;
                hi[i][j] = high;
            }
        }
        return hi[0][n - 1];
    }
}
