class Solution {
    public long findMaximumElegance(int[][] items, int k) {
        int n = items.length;
        int[][] ordered = items.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(b[0], a[0]));
        boolean[] seen = new boolean[n + 1];
        // Profits of taken items whose category was already covered. The smallest is last.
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
        long topK = total + distinct * distinct;
        long best = topK;
        for (int i = k; i < n && dupCount > 0; i++) {
            int cat = ordered[i][1];
            if (seen[cat]) continue;
            // Swap the smallest repeat for an item that brings a new category.
            seen[cat] = true;
            distinct++;
            long givenUp = dups[--dupCount];
            total += ordered[i][0] - givenUp;
            long elegance = total + distinct * distinct;
            best = Math.max(best, elegance);
        }
        return best;
    }
}
