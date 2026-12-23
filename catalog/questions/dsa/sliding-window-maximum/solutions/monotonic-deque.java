class Solution {
    public List<Integer> maxSlidingWindow(int[] nums, int k) {
        Deque<Integer> window = new ArrayDeque<>(); // positions still waiting, their values decreasing from front to back
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int start = Math.max(0, i - k + 1); // the window is start..i
            // The front has left the window.
            if (!window.isEmpty() && window.peekFirst() < start) window.pollFirst();
            // The back is no larger than the new number, and it leaves sooner.
            while (!window.isEmpty() && nums[window.peekLast()] <= nums[i]) window.pollLast();
            window.offerLast(i);
            if (i >= k - 1) {
                int largest = nums[window.peekFirst()];
                result.add(largest);
            }
        }
        return result;
    }
}
