class Solution {
    public long totalCost(int[] costs, int k, int candidates) {
        int n = costs.length;
        // [cost, position] for the candidates at each end: cheapest first, then earliest.
        Comparator<int[]> order = (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]);
        PriorityQueue<int[]> left = new PriorityQueue<>(order);
        PriorityQueue<int[]> right = new PriorityQueue<>(order);
        int lo = 0, hi = n - 1;
        while (left.size() < candidates && lo <= hi) {
            left.add(new int[]{costs[lo], lo});
            lo++;
        }
        while (right.size() < candidates && lo <= hi) {
            right.add(new int[]{costs[hi], hi});
            hi--;
        }
        long total = 0;
        for (int s = 0; s < k; s++) {
            boolean fromRight = !right.isEmpty() && (left.isEmpty() || order.compare(right.peek(), left.peek()) < 0);
            if (fromRight) {
                total += right.poll()[0];
                if (lo <= hi) {
                    right.add(new int[]{costs[hi], hi});
                    hi--;
                }
            } else {
                total += left.poll()[0];
                if (lo <= hi) {
                    left.add(new int[]{costs[lo], lo});
                    lo++;
                }
            }
        }
        return total;
    }
}
