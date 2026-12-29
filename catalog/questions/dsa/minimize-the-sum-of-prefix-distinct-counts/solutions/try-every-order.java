class Solution {
    public long minPrefixDistinctSum(int[] nums) {
        int[] order = nums.clone();
        Arrays.sort(order);
        long best = Long.MAX_VALUE;
        do {
            Set<Integer> seen = new HashSet<>();
            long total = 0;
            for (int x : order) {
                seen.add(x);
                total += seen.size();
            }
            best = Math.min(best, total);
        } while (nextOrder(order));
        return best;
    }

    // Moves to the next different order, or returns false after the last one.
    private boolean nextOrder(int[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] >= order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] <= order[i]) j--;
        swap(order, i, j);
        for (int a = i + 1, b = order.length - 1; a < b; a++, b--) swap(order, a, b);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int held = order[a];
        order[a] = order[b];
        order[b] = held;
    }
}
