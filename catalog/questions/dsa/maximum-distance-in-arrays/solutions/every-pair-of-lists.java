class Solution {
    public int maxDistance(int[][] arrays) {
        int best = 0;
        int m = arrays.length;
        for (int i = 0; i < m; i++) {
            int[] a = arrays[i];
            for (int j = i + 1; j < m; j++) {
                int[] b = arrays[j];
                // Both lists are sorted, so the farthest pair is one list's last value and the other's first.
                int oneWay = Math.abs(a[a.length - 1] - b[0]);
                int otherWay = Math.abs(b[b.length - 1] - a[0]);
                best = Math.max(best, Math.max(oneWay, otherWay));
            }
        }
        return best;
    }
}
