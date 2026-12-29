class Solution {
    public int numWays(String s) {
        final long MOD = 1_000_000_007L;
        int n = s.length();
        int[] ones = new int[n];
        int k = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') ones[k++] = i;
        }
        if (k % 3 != 0) return 0;
        // Any two of the n - 1 places between neighbours work.
        if (k == 0) return (int) ((long) (n - 1) * (n - 2) / 2 % MOD);
        int share = k / 3;
        // Where the first piece's last one is, where the middle piece's ones start and end, and where the last piece's start.
        int end1 = ones[share - 1], start2 = ones[share];
        int end2 = ones[2 * share - 1], start3 = ones[2 * share];
        // A cut can fall right after the last one of a piece, or after any zero before the next one.
        long first = start2 - end1;
        long second = start3 - end2;
        long ways = first * second % MOD;
        return (int) ways;
    }
}
