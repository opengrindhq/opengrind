class Solution {
    public int countCovered(int n, int[] xs, int[] ys) {
        int[] rowLo = new int[n + 1];
        int[] rowHi = new int[n + 1];
        int[] colLo = new int[n + 1];
        int[] colHi = new int[n + 1];
        Arrays.fill(rowLo, n + 1);
        Arrays.fill(colLo, n + 1);
        for (int i = 0; i < xs.length; i++) {
            int x = xs[i], y = ys[i];
            rowLo[y] = Math.min(rowLo[y], x);
            rowHi[y] = Math.max(rowHi[y], x);
            colLo[x] = Math.min(colLo[x], y);
            colHi[x] = Math.max(colHi[x], y);
        }
        int count = 0;
        for (int i = 0; i < xs.length; i++) {
            int x = xs[i], y = ys[i];
            if (rowLo[y] < x && x < rowHi[y] && colLo[x] < y && y < colHi[x]) count++;
        }
        return count;
    }
}
