class Solution {
    public int longestSubarray(int[] nums, int limit) {
        Deque<Integer> largest = new ArrayDeque<>(); // positions whose values fall from front to back
        Deque<Integer> smallest = new ArrayDeque<>(); // positions whose values rise from front to back
        int left = 0;
        int best = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            while (!largest.isEmpty() && nums[largest.peekLast()] <= value) {
                largest.pollLast(); // no larger than value, and it leaves sooner
            }
            largest.addLast(right);
            while (!smallest.isEmpty() && nums[smallest.peekLast()] >= value) {
                smallest.pollLast(); // no smaller than value, and it leaves sooner
            }
            smallest.addLast(right);
            int high = nums[largest.peekFirst()];
            int low = nums[smallest.peekFirst()];
            int spread = high - low;
            while (spread > limit) {
                int gone = left; // the leftmost value leaves the run
                left++;
                if (largest.peekFirst() == gone) {
                    largest.pollFirst();
                }
                if (smallest.peekFirst() == gone) {
                    smallest.pollFirst();
                }
                high = nums[largest.peekFirst()];
                low = nums[smallest.peekFirst()];
                spread = high - low;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
