class Solution {
    public long minimumRemoval(int[] beans) {
        int[] sorted = beans.clone();
        Arrays.sort(sorted);
        long total = 0;
        for (int b : sorted) total += b;
        long n = sorted.length, best = total;
        for (int i = 0; i < n; i++) {
            best = Math.min(best, total - (n - i) * sorted[i]);
        }
        return best;
    }
}
