class Solution {
    public int[][] placeRooks(int n, int[][] rooks) {
        boolean[] usedRow = new boolean[n];
        boolean[] usedCol = new boolean[n];
        for (int[] rook : rooks) {
            usedRow[rook[0]] = true;
            usedCol[rook[1]] = true;
        }
        int k = n - rooks.length;
        int[][] res = new int[k][2];
        int r = 0, c = 0;
        for (int i = 0; i < k; i++) {
            while (usedRow[r]) r++;
            while (usedCol[c]) c++;
            res[i][0] = r;
            res[i][1] = c;
            r++;
            c++;
        }
        return res;
    }
}
