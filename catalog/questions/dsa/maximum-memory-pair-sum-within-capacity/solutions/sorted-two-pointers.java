class Solution {
    public long countBestSelections(long[] downloads, long[] games, long capacity) {
        long[] d = downloads.clone();
        long[] g = games.clone();
        Arrays.sort(d);
        Arrays.sort(g);
        long best = 0;
        for (long x : d) if (x <= capacity) best = Math.max(best, x);
        for (long y : g) if (y <= capacity) best = Math.max(best, y);
        int j = g.length - 1;
        for (long x : d) {
            while (j >= 0 && x + g[j] > capacity) j--;
            if (j >= 0) {
                long total = x + g[j];
                best = Math.max(best, total);
            }
        }
        HashMap<Long, Long> counts = new HashMap<>();
        for (long y : g) counts.merge(y, 1L, Long::sum);
        long count = 0;
        for (long x : d) {
            long need = best - x;
            count += counts.getOrDefault(need, 0L);
            if (x == best) count++;
        }
        for (long y : g) if (y == best) count++;
        return count;
    }
}
