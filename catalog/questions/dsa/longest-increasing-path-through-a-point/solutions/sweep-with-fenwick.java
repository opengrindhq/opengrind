class Solution {
    public int maxPathLength(int[][] coordinates, int k) {
        int n = coordinates.length;
        int[] sortedY = new int[n];
        for (int i = 0; i < n; i++) sortedY[i] = coordinates[i][1];
        Arrays.sort(sortedY);
        int m = 0;
        int[] ys = new int[n];
        for (int i = 0; i < n; i++) {
            if (i == 0 || sortedY[i] != sortedY[i - 1]) ys[m++] = sortedY[i];
        }
        int[] rank = new int[n];
        for (int i = 0; i < n; i++) rank[i] = lowerBound(ys, m, coordinates[i][1]) + 1;
        Integer[] boxed = new Integer[n];
        for (int i = 0; i < n; i++) boxed[i] = i;
        Arrays.sort(boxed, (a, b) -> Integer.compare(coordinates[a][0], coordinates[b][0]));
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = boxed[i];
        int[] before = longestEnding(coordinates, order, rank, m);
        int[] mirror = new int[n];
        for (int i = 0; i < n; i++) mirror[i] = m + 1 - rank[i];
        int[] reversed = new int[n];
        for (int i = 0; i < n; i++) reversed[i] = order[n - 1 - i];
        int[] after = longestEnding(coordinates, reversed, mirror, m);
        return before[k] + after[k] - 1;
    }

    private int[] longestEnding(int[][] coordinates, int[] sweep, int[] keyRank, int m) {
        int n = sweep.length;
        int[] tree = new int[m + 1];
        int[] best = new int[n];
        int start = 0;
        while (start < n) {
            int end = start;
            int x = coordinates[sweep[start]][0];
            while (end < n && coordinates[sweep[end]][0] == x) end++;
            for (int t = start; t < end; t++) {
                int p = sweep[t];
                int r = keyRank[p];
                int longest = 0;  // among the stored points with a smaller rank
                for (int i = r - 1; i > 0; i -= i & -i) longest = Math.max(longest, tree[i]);
                best[p] = longest + 1;
            }
            for (int t = start; t < end; t++) {
                int p = sweep[t];
                for (int i = keyRank[p]; i <= m; i += i & -i) tree[i] = Math.max(tree[i], best[p]);
            }
            start = end;
        }
        return best;
    }

    private int lowerBound(int[] sorted, int size, int value) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int middle = (lo + hi) >>> 1;
            if (sorted[middle] < value) {
                lo = middle + 1;
            } else {
                hi = middle;
            }
        }
        return lo;
    }
}
