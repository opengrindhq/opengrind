class Solution {
    public long[] minAndMax(String exp) {
        int n = (exp.length() + 1) / 2;
        long[][] low = new long[n][n];
        long[][] high = new long[n][n];
        for (int i = 0; i < n; i++) {
            low[i][i] = high[i][i] = exp.charAt(2 * i) - '0';
        }
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                long lo = Long.MAX_VALUE, hi = Long.MIN_VALUE;
                for (int k = i; k < j; k++) {
                    char op = exp.charAt(2 * k + 1);
                    for (long a : new long[]{low[i][k], high[i][k]}) {
                        for (long b : new long[]{low[k + 1][j], high[k + 1][j]}) {
                            long v = op == '+' ? a + b : a * b;
                            lo = Math.min(lo, v);
                            hi = Math.max(hi, v);
                        }
                    }
                }
                low[i][j] = lo;
                high[i][j] = hi;
            }
        }
        return new long[]{low[0][n - 1], high[0][n - 1]};
    }
}
