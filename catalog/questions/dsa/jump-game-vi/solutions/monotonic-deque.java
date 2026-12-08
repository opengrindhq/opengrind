class Solution {
    public int maxResult(int[] nums, int k) {
        int n = nums.length;
        long[] best = new long[n];
        best[0] = nums[0];
        ArrayDeque<Integer> candidates = new ArrayDeque<>();
        candidates.addLast(0);
        for (int i = 1; i < n; i++) {
            if (candidates.peekFirst() < i - k) candidates.pollFirst();
            best[i] = nums[i] + best[candidates.peekFirst()];
            while (!candidates.isEmpty() && best[candidates.peekLast()] <= best[i]) candidates.pollLast();
            candidates.addLast(i);
        }
        return (int) best[n - 1];
    }
}
