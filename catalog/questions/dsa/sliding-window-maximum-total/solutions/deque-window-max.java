class Solution {
    public long maxTotal(int days, int window, long[] costs) {
        Deque<Integer> best = new ArrayDeque<>();
        long total = 0;
        for (int i = 0; i < costs.length; i++) {
            while (!best.isEmpty() && costs[best.peekLast()] <= costs[i]) best.pollLast();
            best.addLast(i);
            if (best.peekFirst() <= i - window) best.pollFirst();
            if (i >= window - 1) total += costs[best.peekFirst()];
        }
        return total;
    }
}
