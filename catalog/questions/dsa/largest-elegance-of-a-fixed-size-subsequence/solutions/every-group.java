class Solution {
    public long findMaximumElegance(int[][] items, int k) {
        // Try every group of k items and keep the best elegance. group holds their positions.
        int n = items.length;
        int[] group = new int[k];
        for (int i = 0; i < k; i++) group[i] = i;
        long best = 0;
        do {
            long profit = 0;
            Set<Integer> covered = new HashSet<>();
            for (int i : group) {
                profit += items[i][0];
                covered.add(items[i][1]);
            }
            long categories = covered.size();
            long elegance = profit + categories * categories;
            best = Math.max(best, elegance);
        } while (nextGroup(group, n));
        return best;
    }

    // Moves group on to the next choice of k positions, or returns false after the last one.
    private boolean nextGroup(int[] group, int n) {
        int k = group.length;
        int i = k - 1;
        while (i >= 0 && group[i] == n - k + i) i--;
        if (i < 0) return false;
        group[i]++;
        for (int j = i + 1; j < k; j++) group[j] = group[j - 1] + 1;
        return true;
    }
}
