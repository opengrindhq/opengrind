class Solution {
    private static long pow10Of(int k) {
        long p = 1;
        for (int i = 0; i < k; i++) p *= 10;
        return p;
    }

    public String nearestPalindromic(String n) {
        int length = n.length();
        long x = Long.parseLong(n);
        int half = (length + 1) / 2;
        // The all-nines number one digit shorter, and the one-with-zeros number one digit longer.
        Set<Long> candidates = new HashSet<>();
        candidates.add(pow10Of(length - 1) - 1);
        candidates.add(pow10Of(length) + 1);
        long prefix = Long.parseLong(n.substring(0, half));
        for (long p = prefix - 1; p <= prefix + 1; p++) {
            String s = Long.toString(p);
            if (s.length() != half) continue;
            String rest = (length % 2 == 1) ? s.substring(0, s.length() - 1) : s;
            candidates.add(Long.parseLong(s + new StringBuilder(rest).reverse()));
        }
        candidates.remove(x);
        long best = -1;
        for (long c : candidates) {
            long d = Math.abs(c - x);
            long bestDiff = best < 0 ? Long.MAX_VALUE : Math.abs(best - x);
            if (best < 0 || d < bestDiff || (d == bestDiff && c < best)) best = c;
        }
        return Long.toString(best);
    }
}
