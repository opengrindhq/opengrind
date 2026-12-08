class Solution {
    public int minimumPossibleSum(int n, int target) {
        final long MOD = 1_000_000_007L;
        long low = Math.min((long) n, target / 2);
        long high = n - low;
        long total = low * (low + 1) / 2 + high * target + high * (high - 1) / 2;
        return (int) (total % MOD);
    }
}
