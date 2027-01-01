class Solution {
    public int countSquares(int[] xs, int[] ys) {
        int n = xs.length;
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    for (int l = k + 1; l < n; l++) {
                        int[] gaps = {
                            gap(xs, ys, i, j), gap(xs, ys, i, k), gap(xs, ys, i, l),
                            gap(xs, ys, j, k), gap(xs, ys, j, l), gap(xs, ys, k, l)
                        };
                        Arrays.sort(gaps);
                        int side = gaps[0], diagonal = gaps[5];
                        if (gaps[3] == side && gaps[4] == diagonal && diagonal == 2 * side) count++;
                    }
                }
            }
        }
        return count;
    }

    private int gap(int[] xs, int[] ys, int p, int q) {
        int dx = xs[p] - xs[q], dy = ys[p] - ys[q];
        return dx * dx + dy * dy;
    }
}
