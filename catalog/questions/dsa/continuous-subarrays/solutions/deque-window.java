class Solution {
    public long continuousSubarrays(int[] nums) {
        ArrayDeque<Integer> highs = new ArrayDeque<>();
        ArrayDeque<Integer> lows = new ArrayDeque<>();
        int left = 0;
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            while (!highs.isEmpty() && nums[highs.peekLast()] <= value) highs.pollLast();
            highs.addLast(right);
            while (!lows.isEmpty() && nums[lows.peekLast()] >= value) lows.pollLast();
            lows.addLast(right);
            while (nums[highs.peekFirst()] - nums[lows.peekFirst()] > 2) {
                left++;
                if (highs.peekFirst() < left) highs.pollFirst();
                if (lows.peekFirst() < left) lows.pollFirst();
            }
            total += right - left + 1;
        }
        return total;
    }
}
