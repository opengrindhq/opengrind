class Solution {
    public long countEqualEnds(long low, long high) {
        return countUpTo(high) - countUpTo(low - 1);
    }

    // Count numbers in [1, n] whose first and last digits match.
    private long countUpTo(long n) {
        if (n <= 0) return 0;
        String s = Long.toString(n);
        int len = s.length();
        long total = 0;
        for (int d = 1; d <= len; d++) {
            String bound = (d == len) ? s : "9".repeat(d);
            for (int a = 1; a <= 9; a++) total += countWithEnds(bound, d, a);
        }
        return total;
    }

    // Strings of d digits, at most bound, that start and end with digit a.
    private long countWithEnds(String bound, int d, int a) {
        long ways = 0;
        for (int i = 0; i < d; i++) {
            int top = bound.charAt(i) - '0';
            long completions = 1;
            for (int j = i + 1; j < d - 1; j++) completions *= 10;
            if (i == 0 || i == d - 1) {
                if (a < top) ways += completions;
                if (a != top) return ways;
            } else {
                ways += (long) top * completions;
            }
        }
        return ways + 1;
    }
}
