class Solution {
    public long maxTotal(int days, int window, long[] costs) {
        Deque<Integer> best = new ArrayDeque<>(); // positions still worth waiting for, costs falling from front to back
        long total = 0;
        for (int i = 0; i < costs.length; i++) {
            int start = i - window + 1; // a day's range is start..i; below 0, the first range isn't full yet
            while (!best.isEmpty() && costs[best.peekLast()] <= costs[i]) best.pollLast(); // beaten
            best.addLast(i);
            if (best.peekFirst() < start) best.pollFirst(); // out of range
            if (start >= 0) {
                int pick = best.peekFirst(); // the front is the costliest in range
                total += costs[pick];
            }
        }
        return total;
    }
}
