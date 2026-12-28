class Solution {
    public long maxValueAfterReverse(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int i = 0; i + 1 < n; i++) total += Math.abs(nums[i] - nums[i + 1]);

        // A piece that touches an end of the list changes one gap, the one at the cut.
        long endGain = 0;
        for (int cut = 0; cut + 1 < n; cut++) {
            int before = nums[cut];
            int after = nums[cut + 1];
            long oldGap = Math.abs(before - after);
            // Reverse the front: nums[0] lands beside after.
            long frontGap = Math.abs(nums[0] - after);
            long frontGain = frontGap - oldGap;
            // Reverse the back: nums[n - 1] lands beside before.
            long backGap = Math.abs(before - nums[n - 1]);
            long backGain = backGap - oldGap;
            endGain = Math.max(endGain, Math.max(frontGain, backGain));
        }

        // A piece in the middle changes two gaps. Each gap is a bar on the number line.
        long earliestEnd = Integer.MAX_VALUE;
        long latestStart = Integer.MIN_VALUE;
        for (int pair = 0; pair + 1 < n; pair++) {
            long start = Math.min(nums[pair], nums[pair + 1]);
            long end = Math.max(nums[pair], nums[pair + 1]);
            earliestEnd = Math.min(earliestEnd, end);
            latestStart = Math.max(latestStart, start);
        }

        // Both new gaps cross the space between the two bars. Below zero, the bars overlap.
        long space = latestStart - earliestEnd;
        long middleGain = 2 * space;
        return total + Math.max(endGain, middleGain);
    }
}
