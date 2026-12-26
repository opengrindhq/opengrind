class Solution {
    public long numberOfPowerfulInt(long start, long finish, int limit, String s) {
        long suffix = Long.parseLong(s);
        long unit = 1;
        for (int i = 0; i < s.length(); i++) {
            unit *= 10;
        }
        long high = countUpTo(finish, suffix, unit, limit);
        long low = countUpTo(start - 1, suffix, unit, limit);
        long answer = high - low;
        return answer;
    }

    private long countUpTo(long n, long suffix, long unit, int limit) {
        // Even the ending on its own is above n.
        if (n < suffix) {
            return 0;
        }
        // The largest leading part that keeps the number at most n.
        long bound = (n - suffix) / unit;
        String digits = Long.toString(bound);
        long width = limit + 1;
        long total = 0;
        for (int i = 0; i < digits.length(); i++) {
            int d = digits.charAt(i) - '0';
            // A smaller allowed digit at this place leaves every later place free.
            long smaller = Math.min(width, d);
            long free = 1;
            for (int k = i + 1; k < digits.length(); k++) {
                free *= width;
            }
            long added = smaller * free;
            total += added;
            if (d > limit) {
                return total;
            }
        }
        // Every digit of the bound is allowed, so the bound itself counts.
        total += 1;
        return total;
    }
}
