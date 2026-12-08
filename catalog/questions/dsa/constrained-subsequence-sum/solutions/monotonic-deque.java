class Solution {
    public int constrainedSubsetSum(int[] nums, int k) {
        int n = nums.length;
        long[] bestEnding = new long[n];
        // Positions whose best sums decrease from front to back; the front is the best pick still in reach.
        ArrayDeque<Integer> window = new ArrayDeque<>();
        long answer = nums[0];
        for (int i = 0; i < n; i++) {
            while (!window.isEmpty() && window.peekFirst() < i - k) {
                window.pollFirst();
            }
            // Carrying a negative sum never helps, so the carry is at least zero.
            long carried = window.isEmpty() ? 0 : Math.max(0, bestEnding[window.peekFirst()]);
            bestEnding[i] = nums[i] + carried;
            answer = Math.max(answer, bestEnding[i]);
            while (!window.isEmpty() && bestEnding[window.peekLast()] <= bestEnding[i]) {
                window.pollLast();
            }
            window.addLast(i);
        }
        return (int) answer;
    }
}
