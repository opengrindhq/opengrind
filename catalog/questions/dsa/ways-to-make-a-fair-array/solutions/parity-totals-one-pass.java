class Solution {
    public int waysToMakeFair(int[] nums) {
        long totalEven = 0;
        long totalOdd = 0;
        for (int i = 0; i < nums.length; i++) {
            if (i % 2 == 0) {
                totalEven += nums[i];
            } else {
                totalOdd += nums[i];
            }
        }
        long leftEven = 0;
        long leftOdd = 0;
        int count = 0;
        for (int i = 0; i < nums.length; i++) {
            long value = nums[i];
            long rightEven = totalEven - leftEven - (i % 2 == 0 ? value : 0);
            long rightOdd = totalOdd - leftOdd - (i % 2 == 1 ? value : 0);
            // Values after position i move one place left, so their even and odd roles swap.
            long evenSum = leftEven + rightOdd;
            long oddSum = leftOdd + rightEven;
            if (evenSum == oddSum) {
                count++;
            }
            if (i % 2 == 0) {
                leftEven += value;
            } else {
                leftOdd += value;
            }
        }
        return count;
    }
}
