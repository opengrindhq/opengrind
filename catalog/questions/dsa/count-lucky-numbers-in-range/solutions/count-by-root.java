class Solution {
    public long countLuckyNumbers(long l, long r) {
        return upTo(r) - upTo(l - 1);
    }

    private static long upTo(long n) {
        if (n <= 0) return 0;
        long s = (long) Math.sqrt((double) n);
        while (s * s > n) s--;
        while ((s + 1) * (s + 1) <= n) s++;
        long total = 3 * (s - 1);
        long[] candidates = {s * s, s * s + s, s * s + 2 * s};
        for (long x : candidates) {
            if (x <= n) total++;
        }
        return total;
    }
}
