class Solution {
    public int[] kWeakestRows(int[][] mat, int k) {
        int m = mat.length;
        int[][] keys = new int[m][];
        for (int i = 0; i < m; i++) {
            int guards = 0;
            for (int cell : mat[i]) guards += cell;
            keys[i] = new int[] {guards, i}; // the guard count first, the row index for ties
        }
        int[][] ranked = keys.clone();
        Arrays.sort(ranked, (a, b) -> a[0] != b[0]
                ? Integer.compare(a[0], b[0])
                : Integer.compare(a[1], b[1]));
        int[] weakest = new int[k];
        for (int place = 0; place < k; place++) weakest[place] = ranked[place][1];
        return weakest;
    }
}
