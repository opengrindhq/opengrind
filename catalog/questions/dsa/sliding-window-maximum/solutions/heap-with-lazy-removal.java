class Solution {
    public List<Integer> maxSlidingWindow(int[] nums, int k) {
        // {value, position}, the largest value on top
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(b[0], a[0]));
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int start = Math.max(0, i - k + 1); // the window is start..i
            heap.offer(new int[] {nums[i], i});
            if (i >= k - 1) {
                while (heap.peek()[1] < start) heap.poll(); // it has left the window
                int top = heap.peek()[1];
                result.add(nums[top]);
            }
        }
        return result;
    }
}
