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
        if (k == 0) return (int) ((long) (n - 1) * (n - 2) / 2 % MOD);
        int share = k / 3;
        long first = ones[share] - ones[share - 1];
        long second = ones[2 * share] - ones[2 * share - 1];
        return (int) (first * second % MOD);
    }
}
