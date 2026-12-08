class Solution {
    public long findMaximumElegance(int[][] items, int k) {
        int n = items.length;
        int[][] ordered = items.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(b[0], a[0]));
        boolean[] seen = new boolean[n + 1];
        long[] dups = new long[n];
        int dupCount = 0;
        long total = 0;
        long distinct = 0;
        for (int i = 0; i < k; i++) {
            total += ordered[i][0];
            int cat = ordered[i][1];
            if (seen[cat]) {
                dups[dupCount++] = ordered[i][0];
            } else {
                seen[cat] = true;
                distinct++;
            }
        }
        long best = total + distinct * distinct;
        for (int i = k; i < n && dupCount > 0; i++) {
            int cat = ordered[i][1];
            if (seen[cat]) continue;
            seen[cat] = true;
            distinct++;
            total += ordered[i][0] - dups[--dupCount];
            best = Math.max(best, total + distinct * distinct);
        }
        return best;
    }
}
