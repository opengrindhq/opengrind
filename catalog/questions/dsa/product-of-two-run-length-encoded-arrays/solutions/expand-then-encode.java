class Solution {
    public int[][] productRle(int[][] a, int[][] b) {
        int[] left = expand(a);
        int[] right = expand(b);
        List<int[]> out = new ArrayList<>();
        for (int k = 0; k < left.length; k++) {
            int p = left[k] * right[k];
            if (!out.isEmpty() && out.get(out.size() - 1)[0] == p) {
                out.get(out.size() - 1)[1]++;
            } else {
                out.add(new int[]{p, 1});
            }
        }
        return out.toArray(new int[0][]);
    }

    private int[] expand(int[][] blocks) {
        int total = 0;
        for (int[] block : blocks) total += block[1];
        int[] values = new int[total];
        int at = 0;
        for (int[] block : blocks) {
            Arrays.fill(values, at, at + block[1], block[0]);
            at += block[1];
        }
        return values;
    }
}
