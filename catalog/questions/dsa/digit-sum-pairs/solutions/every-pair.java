class Solution {
    public long countEqualDigitSumPairs(int[] nums) {
        int[] sums = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            sums[i] = addDigits(nums[i]);
        }
        long pairs = 0;
        for (int i = 0; i < nums.length - 1; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                if (sums[i] == sums[j]) {
                    pairs += 1;
                }
            }
        }
        return pairs > 0 ? pairs : -1;
    }

    private int addDigits(int number) {
        int total = 0;
        int rest = number;
        while (rest > 0) {
            total += rest % 10;
            rest /= 10;
        }
        return total;
    }
}
