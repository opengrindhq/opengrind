class Solution {
    public int maxResult(int[] nums, int k) {
        int n = nums.length;
        int[] best = new int[n]; // best[i]: the largest score of a walk that lands on i
        best[0] = nums[0];
        // Positions still worth jumping from, their scores decreasing from front to back.
        ArrayDeque<Integer> candidates = new ArrayDeque<>();
        candidates.addLast(0);
        for (int i = 1; i < n; i++) {
            int start = Math.max(0, i - k); // the furthest position that can jump to i
            if (candidates.peekFirst() < start) {
                candidates.pollFirst(); // it is out of reach for good
            }
            int source = candidates.peekFirst(); // the front holds the best score in reach
            int total = nums[i] + best[source];
            best[i] = total;
            while (!candidates.isEmpty() && best[candidates.peekLast()] <= total) {
                candidates.pollLast(); // no larger than total, and it goes out of reach sooner
            }
            candidates.addLast(i);
        }
        return best[n - 1];
    }
}
