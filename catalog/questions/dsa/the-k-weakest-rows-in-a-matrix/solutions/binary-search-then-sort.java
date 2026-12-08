class Solution {
    public int[] kWeakestRows(int[][] mat, int k) {
        int m = mat.length;
        int[] counts = new int[m];
        for (int i = 0; i < m; i++) {
            int[] row = mat[i];
            int lo = 0, hi = row.length;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (row[mid] == 1) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            counts[i] = lo;
        }
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> counts[a] != counts[b]
                ? Integer.compare(counts[a], counts[b])
                : Integer.compare(a, b));
        int[] result = new int[k];
        for (int i = 0; i < k; i++) result[i] = order[i];
        return result;
    }
}
