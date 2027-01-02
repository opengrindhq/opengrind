class Solution {
    public int maxCircularSum(int[] arr) {
        int[] order = arr.clone();
        Arrays.sort(order);
        int n = order.length;
        int[] gaps = new int[n];
        int best = 0;
        do {
            int total = 0;
            for (int i = 0; i < n; i++) {
                gaps[i] = Math.abs(order[i] - order[(i + 1) % n]);
                total += gaps[i];
            }
            best = Math.max(best, total);
        } while (nextOrder(order));
        return best;
    }

    // Changes order to the next one in dictionary order. False when there is none.
    // A circle has no start, so the first value stays where it is.
    private boolean nextOrder(int[] order) {
        int a = order.length - 2;
        while (a >= 1 && order[a] >= order[a + 1]) a--;
        if (a < 1) return false;
        int b = order.length - 1;
        while (order[b] <= order[a]) b--;
        swap(order, a, b);
        for (int lo = a + 1, hi = order.length - 1; lo < hi; lo++, hi--) swap(order, lo, hi);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int kept = order[a];
        order[a] = order[b];
        order[b] = kept;
    }
}
