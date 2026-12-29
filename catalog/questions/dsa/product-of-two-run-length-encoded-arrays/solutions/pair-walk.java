class Solution {
    public int[][] productRle(int[][] a, int[][] b) {
        List<int[]> out = new ArrayList<>();
        int i = 0, j = 0;
        int ra = a[0][1], rb = b[0][1];
        while (i < a.length && j < b.length) {
            int x = a[i][0], y = b[j][0];
            int take = Math.min(ra, rb);
            int value = x * y;
            if (!out.isEmpty() && out.get(out.size() - 1)[0] == value) {
                out.get(out.size() - 1)[1] += take;
            } else {
                out.add(new int[]{value, take});
            }
            ra -= take;
            rb -= take;
            if (ra == 0) {
                i++;
                if (i < a.length) ra = a[i][1];
            }
            if (rb == 0) {
                j++;
                if (j < b.length) rb = b[j][1];
            }
        }
        return out.toArray(new int[0][]);
    }
}
