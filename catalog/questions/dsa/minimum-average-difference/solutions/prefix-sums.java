class Solution {
    public int minimumAverageDifference(int[] nums) {
        int n = nums.length;
        long totalSum = 0;
        for (int x : nums) {
            totalSum += x;
        }

        long leftSum = 0;
        long minDiff = Long.MAX_VALUE;
        int bestIndex = 0;

        for (int i = 0; i < n; i++) {
            leftSum += nums[i];
            // What isn't on the left is on the right.
            long rightSum = totalSum - leftSum;
            int leftCount = i + 1;
            int rightCount = n - leftCount;

            long leftAvg = leftSum / leftCount;
            // The average of no numbers is 0.
            long rightAvg = rightCount > 0 ? rightSum / rightCount : 0;

            long diff = Math.abs(leftAvg - rightAvg);
            if (diff < minDiff) {
                minDiff = diff;
                bestIndex = i;
            }
        }
        return bestIndex;
    }
}
