class Solution {
    public int[][] multiply(int[][] mat1, int[][] mat2) {
        int m = mat1.length, k = mat1[0].length, n = mat2[0].length;
        List<int[]>[] nonzero = new ArrayList[k];
        for (int x = 0; x < k; x++) {
            nonzero[x] = new ArrayList<>();
            for (int j = 0; j < n; j++) {
                if (mat2[x][j] != 0) nonzero[x].add(new int[]{j, mat2[x][j]});
            }
        }

        int[][] res = new int[m][n];
        for (int i = 0; i < m; i++) {
            for (int x = 0; x < k; x++) {
                int a = mat1[i][x];
                if (a == 0) continue;
                for (int[] entry : nonzero[x]) {
                    res[i][entry[0]] += a * entry[1];
                }
            }
        }
        return res;
    }
}
