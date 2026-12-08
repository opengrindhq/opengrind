class Solution {
    public long numberOfPowerfulInt(long start, long finish, int limit, String s) {
        long suffix = Long.parseLong(s);
        long unit = 1;
        for (int i = 0; i < s.length(); i++) {
            unit *= 10;
        }
        return countUpTo(finish, suffix, unit, limit) - countUpTo(start - 1, suffix, unit, limit);
    }

    private long countUpTo(long n, long suffix, long unit, int limit) {
        if (n < suffix) {
            return 0;
        }
        String digits = Long.toString((n - suffix) / unit);
        long width = limit + 1;
        long total = 0;
        for (int i = 0; i < digits.length(); i++) {
            int d = digits.charAt(i) - '0';
            long weight = 1;
            for (int k = i + 1; k < digits.length(); k++) {
                weight *= width;
            }
            total += Math.min(width, d) * weight;
            if (d > limit) {
                return total;
            }
        }
        return total + 1;
    }
}
