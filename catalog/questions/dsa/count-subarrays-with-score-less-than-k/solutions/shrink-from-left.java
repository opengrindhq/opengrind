class Solution {
    public long countSubarrays(int[] nums, long k) {
        long total = 0, runSum = 0;
        int left = 0;
        for (int right = 0; right < nums.length; right++) {
            runSum += nums[right];
            int length = right - left + 1;
            long score = runSum * length;
            // A longer run from `left` scores even more, so this start is finished: move past it.
            while (score >= k) {
                runSum -= nums[left];
                left++;
                length--;
                score = runSum * length;
            }
            // Every start from `left` to `right` gives a run scoring below k.
            total += length;
        }
        return total;
    }
}
