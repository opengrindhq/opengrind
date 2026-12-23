class Solution {
    public long continuousSubarrays(int[] nums) {
        ArrayDeque<Integer> highs = new ArrayDeque<>(); // positions whose values fall from front to back
        ArrayDeque<Integer> lows = new ArrayDeque<>(); // positions whose values rise from front to back
        int left = 0;
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            while (!highs.isEmpty() && nums[highs.peekLast()] <= value) {
                highs.pollLast(); // no larger than value, and it leaves sooner
            }
            highs.addLast(right);
            while (!lows.isEmpty() && nums[lows.peekLast()] >= value) {
                lows.pollLast(); // no smaller than value, and it leaves sooner
            }
            lows.addLast(right);
            int high = nums[highs.peekFirst()];
            int low = nums[lows.peekFirst()];
            int span = high - low;
            while (span > 2) {
                int gone = left; // the leftmost value leaves the window
                left++;
                if (highs.peekFirst() == gone) {
                    highs.pollFirst();
                }
                if (lows.peekFirst() == gone) {
                    lows.pollFirst();
                }
                high = nums[highs.peekFirst()];
                low = nums[lows.peekFirst()];
                span = high - low;
            }
            int count = right - left + 1; // the runs that end at right
            total += count;
        }
        return total;
    }
}
