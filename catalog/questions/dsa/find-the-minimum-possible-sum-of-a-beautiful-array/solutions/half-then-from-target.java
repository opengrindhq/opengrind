class Solution {
    // first, first + 1, ...: count copies of first, plus the extras 0, 1, ..., count - 1.
    private long sumFrom(long first, long count) {
        return count * first + count * (count - 1) / 2;
    }

    public int minimumPossibleSum(int n, int target) {
        final long MOD = 1_000_000_007L;
        long low = Math.min(n, target / 2);  // how many of 1, 2, 3, ... we take
        long high = n - low;  // how many of target, target + 1, ... we take
        long lowSum = sumFrom(1, low);
        long highSum = sumFrom(target, high);
        long total = lowSum + highSum;
        return (int) (total % MOD);
    }
}
