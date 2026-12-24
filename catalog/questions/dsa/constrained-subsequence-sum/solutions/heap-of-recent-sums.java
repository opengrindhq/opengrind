class Solution {
    public int constrainedSubsetSum(int[] nums, int k) {
        int n = nums.length;
        int[] bestEnding = new int[n]; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        // Positions, the one with the largest best sum on top.
        PriorityQueue<Integer> heap = new PriorityQueue<>((a, b) -> Integer.compare(bestEnding[b], bestEnding[a]));
        int answer = nums[0];
        for (int i = 0; i < n; i++) {
            int start = Math.max(0, i - k); // the furthest earlier pick in reach
            while (!heap.isEmpty() && heap.peek() < start) {
                heap.poll(); // it is out of reach for good
            }
            // A negative sum is never carried: starting fresh is better.
            int carried = heap.isEmpty() ? 0 : Math.max(0, bestEnding[heap.peek()]);
            bestEnding[i] = nums[i] + carried;
            answer = Math.max(answer, bestEnding[i]);
            heap.add(i);
        }
        return answer;
    }
}
