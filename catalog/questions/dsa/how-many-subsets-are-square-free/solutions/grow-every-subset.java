class Solution {
    private static final long MOD = 1000000007L;
    private static final int[] PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    public int squareFreeSubsets(int[] nums) {
        return (int) ((extend(nums, 0, 1) - 1 + MOD) % MOD);
    }

    // A prime that is in the product twice, or 0 when there is none.
    private int repeatedPrime(long product) {
        for (int p : PRIMES) {
            if (product % (p * p) == 0) {
                return p;
            }
        }
        return 0;
    }

    // Counts this subset and every square-free one made by adding later positions to it.
    private long extend(int[] nums, int start, long product) {
        long total = 1;
        for (int i = start; i < nums.length; i++) {
            int value = nums[i];
            long grown = product * value;
            int repeated = repeatedPrime(grown);
            boolean squareFree = repeated == 0;
            if (squareFree) {
                total += extend(nums, i + 1, grown);
            }
        }
        return total % MOD;
    }
}
