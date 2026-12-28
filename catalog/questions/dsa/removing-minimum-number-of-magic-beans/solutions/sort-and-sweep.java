class Solution {
    public long minimumRemoval(int[] beans) {
        int[] sizes = beans.clone();
        Arrays.sort(sizes);
        long total = 0;
        for (int b : sizes) total += b;
        int n = sizes.length;
        long best = total;
        for (int i = 0; i < n; i++) {
            int size = sizes[i];
            // Bags before index i are emptied; bags from index i onward are trimmed down to size.
            long count = n - i;
            long kept = count * size;
            long cost = total - kept;
            best = Math.min(best, cost);
        }
        return best;
    }
}
