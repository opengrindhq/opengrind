class Solution {
    private static final int MOD = 1000000007;
    private static final int[] PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};

    public int countGoodSubsets(int[] nums) {
        return choose(nums, 0, 1);
    }

    private int choose(int[] nums, int i, long product) {
        if (repeatsPrime(product)) return 0;
        if (i == nums.length) return product > 1 ? 1 : 0;
        int value = nums[i];
        long total = 0;
        // Taking the value multiplies the product by it. Skipping it multiplies by 1.
        for (int factor : new int[] {value, 1}) {
            total += choose(nums, i + 1, product * factor);
        }
        int count = (int) (total % MOD);
        return count;
    }

    private boolean repeatsPrime(long product) {
        for (int p : PRIMES) {
            if (product % (p * p) == 0) return true;
        }
        return false;
    }
}
