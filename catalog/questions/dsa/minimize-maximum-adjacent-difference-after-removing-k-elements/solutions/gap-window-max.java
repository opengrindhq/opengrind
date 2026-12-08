class Solution {
    public int minMaxGap(int[] values, int k) {
        int n = values.length;
        int width = n - k - 1;
        int[] gaps = new int[n - 1];
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        ArrayDeque<Integer> dq = new ArrayDeque<>();
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < n - 1; i++) {
            while (!dq.isEmpty() && gaps[dq.peekLast()] <= gaps[i]) dq.pollLast();
            dq.addLast(i);
            if (dq.peekFirst() <= i - width) dq.pollFirst();
            if (i >= width - 1) best = Math.min(best, gaps[dq.peekFirst()]);
        }
        return best;
    }
}
