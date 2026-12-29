class Solution {
    public long maxValue(String expression) {
        int len = expression.length();
        int n = (len + 1) / 2;
        long[] nums = new long[n];
        char[] ops = new char[n - 1];
        for (int c = 0; c < len; c++) {
            if (c % 2 == 0) nums[c / 2] = expression.charAt(c) - '0';
            else ops[c / 2] = expression.charAt(c);
        }
        long[][] lo = new long[n][n];
        long[][] hi = new long[n][n];
        for (int d = 0; d < n; d++) lo[d][d] = hi[d][d] = nums[d];
        for (int size = 2; size <= n; size++) {
            for (int i = 0; i + size <= n; i++) {
                int j = i + size - 1;
                long low = Long.MAX_VALUE, high = Long.MIN_VALUE;
                for (int k = i; k < j; k++) {
                    long aLo = lo[i][k], aHi = hi[i][k];
                    long bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                    char op = ops[k];
                    long least, most;
                    if (op == '+') {
                        least = aLo + bLo;
                        most = aHi + bHi;
                    } else if (op == '-') {
                        least = aLo - bHi;
                        most = aHi - bLo;
                    } else {
                        long p = aLo * bLo, q = aLo * bHi, r = aHi * bLo, s = aHi * bHi;
                        least = Math.min(Math.min(p, q), Math.min(r, s));
                        most = Math.max(Math.max(p, q), Math.max(r, s));
                    }
                    low = Math.min(low, least);
                    high = Math.max(high, most);
                }
                lo[i][j] = low;
                hi[i][j] = high;
            }
        }
        return hi[0][n - 1];
    }
}
