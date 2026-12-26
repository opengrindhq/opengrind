class Solution {
    public int countPairings(int n) {
        final long MOD = 1000000007L;
        if (n <= 1) return 1;  // nobody: do nothing. One friend: single.
        long ways = 0;
        for (int group = 1; group <= 2; group++) {  // the last friend is single, or in a pair
            long choices = group == 1 ? 1 : n - 1;  // a pair needs a partner
            int left = n - group;
            long rest = countPairings(left);
            long total = (ways + choices * rest) % MOD;
            ways = total;
        }
        return (int) ways;
    }
}
