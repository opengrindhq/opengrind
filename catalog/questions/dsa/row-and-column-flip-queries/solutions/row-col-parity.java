class Solution {
    public int[] flipQueries(int m, int n, int[][] queries) {
        int[] rowBit = new int[m + 1];
        int[] colBit = new int[n + 1];
        int onesRows = 0, onesCols = 0;
        List<Integer> out = new ArrayList<>();
        for (int[] q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    rowBit[idx] ^= 1;
                    onesRows += rowBit[idx] == 1 ? 1 : -1;
                } else {
                    colBit[idx] ^= 1;
                    onesCols += colBit[idx] == 1 ? 1 : -1;
                }
            } else if (axis == 0) {
                out.add(rowBit[idx] == 0 ? n - onesCols : onesCols);
            } else {
                out.add(colBit[idx] == 0 ? m - onesRows : onesRows);
            }
        }
        int[] res = new int[out.size()];
        for (int i = 0; i < res.length; i++) {
            res[i] = out.get(i);
        }
        return res;
    }
}
