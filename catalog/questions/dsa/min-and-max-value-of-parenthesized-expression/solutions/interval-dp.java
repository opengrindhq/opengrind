class Solution {
    public long[] minAndMax(String exp) {
        int n = (exp.length() + 1) / 2;
        long[][] low = new long[n][n];
        long[][] high = new long[n][n];
        for (int d = 0; d < n; d++) {
            low[d][d] = high[d][d] = exp.charAt(2 * d) - '0';
        }
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size - 1 < n; i++) {
                int j = i + size - 1;
                long least = Long.MAX_VALUE, greatest = Long.MIN_VALUE;
                for (int k = i; k < j; k++) {
                    char op = exp.charAt(2 * k + 1);
                    long leftLow = low[i][k], leftHigh = high[i][k];
                    long rightLow = low[k + 1][j], rightHigh = high[k + 1][j];
                    long splitLow = Long.MAX_VALUE, splitHigh = Long.MIN_VALUE;
                    for (long a : new long[]{leftLow, leftHigh}) {
                        for (long b : new long[]{rightLow, rightHigh}) {
                            long value = op == '+' ? a + b : a * b;
                            splitLow = Math.min(splitLow, value);
                            splitHigh = Math.max(splitHigh, value);
                        }
                    }
                    least = Math.min(least, splitLow);
                    greatest = Math.max(greatest, splitHigh);
                }
                low[i][j] = least;
                high[i][j] = greatest;
            }
        }
        return new long[]{low[0][n - 1], high[0][n - 1]};
    }
}
