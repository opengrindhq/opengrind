class Solution {
    public int minMaxGap(int[] values, int k) {
        int n = values.length;
        int width = n - k - 1; // the n - k values kept have this many gaps between them
        int[] gaps = new int[n - 1];
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        // positions of gaps that can still be a largest, decreasing from front to back
        ArrayDeque<Integer> waiting = new ArrayDeque<>();
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < n - 1; i++) {
            int gap = gaps[i];
            int start = Math.max(0, i - width + 1); // the window is start..i
            while (!waiting.isEmpty() && gaps[waiting.peekLast()] <= gap) waiting.pollLast(); // beaten
            waiting.addLast(i);
            if (waiting.peekFirst() < start) waiting.pollFirst(); // it has left the window
            if (i >= width - 1) {
                int front = waiting.peekFirst();
                int largest = gaps[front];
                best = Math.min(best, largest);
            }
        }
        return best;
    }
}
