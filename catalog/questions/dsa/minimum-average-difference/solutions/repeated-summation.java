import java.util.Arrays;

class Solution {
    public int minimumAverageDifference(int[] nums) {
        int n = nums.length;
        long minDiff = Long.MAX_VALUE;
        int bestIndex = 0;

        for (int i = 0; i < n; i++) {
            int leftCount = i + 1;
            int rightCount = n - leftCount;
            // Copy out each part and add it up from scratch.
            long leftSum = sum(Arrays.copyOfRange(nums, 0, leftCount));
            long rightSum = sum(Arrays.copyOfRange(nums, leftCount, n));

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

    private long sum(int[] part) {
        long total = 0;
        for (int x : part) {
            total += x;
        }
        return total;
    }
}
