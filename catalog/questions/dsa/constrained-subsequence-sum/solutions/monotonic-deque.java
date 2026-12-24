class Solution {
    public int constrainedSubsetSum(int[] nums, int k) {
        int n = nums.length;
        int[] bestEnding = new int[n]; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        // Positions still worth carrying from, their best sums decreasing from front to back.
        ArrayDeque<Integer> window = new ArrayDeque<>();
        int answer = nums[0];
        for (int i = 0; i < n; i++) {
            int start = Math.max(0, i - k); // the furthest earlier pick in reach
            while (!window.isEmpty() && window.peekFirst() < start) {
                window.pollFirst(); // it is out of reach for good
            }
            // A negative sum is never carried: starting fresh is better.
            int carried = window.isEmpty() ? 0 : Math.max(0, bestEnding[window.peekFirst()]);
            int total = nums[i] + carried;
            bestEnding[i] = total;
            answer = Math.max(answer, total);
            while (!window.isEmpty() && bestEnding[window.peekLast()] <= total) {
                window.pollLast(); // no larger than total, and it goes out of reach sooner
            }
            window.addLast(i);
        }
        return answer;
    }
}
