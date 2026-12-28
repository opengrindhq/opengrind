class Solution {
    public int[] flipQueries(int m, int n, int[][] queries) {
        // 1 for a line flipped an odd number of times, 0 for any other. Slot 0 is unused.
        int[] rowBit = new int[m + 1];
        int[] colBit = new int[n + 1];
        List<Integer> out = new ArrayList<>();
        for (int[] q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    rowBit[idx] ^= 1;
                } else {
                    colBit[idx] ^= 1;
                }
            } else {
                // A cell is 0 when its row bit equals its column bit.
                int zeros = 0;
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) if (colBit[c] == rowBit[idx]) zeros++;
                } else {
                    for (int r = 1; r <= m; r++) if (rowBit[r] == colBit[idx]) zeros++;
                }
                out.add(zeros);
            }
        }
        int[] res = new int[out.size()];
        for (int i = 0; i < res.length; i++) {
            res[i] = out.get(i);
        }
        return res;
    }
}
