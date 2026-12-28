class Solution {
    public int waysToMakeFair(int[] nums) {
        int count = 0;
        for (int skip = 0; skip < nums.length; skip++) {
            int[] rest = new int[nums.length - 1];
            for (int j = 0; j < rest.length; j++) {
                rest[j] = j < skip ? nums[j] : nums[j + 1];
            }
            long evenSum = 0;
            long oddSum = 0;
            for (int j = 0; j < rest.length; j++) {
                if (j % 2 == 0) {
                    evenSum += rest[j];
                } else {
                    oddSum += rest[j];
                }
            }
            if (evenSum == oddSum) {
                count++;
            }
        }
        return count;
    }
}
