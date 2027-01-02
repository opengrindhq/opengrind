class Solution {
    public String kthSmallestPath(int[] destination, int k) {
        long[][] choose = new long[31][31];
        for (int i = 0; i <= 30; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= i; j++) {
                choose[i][j] = choose[i - 1][j - 1] + choose[i - 1][j];
            }
        }
        int h = destination[0], v = destination[1];
        long rest = k;
        StringBuilder out = new StringBuilder();
        while (h + v > 0) {
            // The block: open routes with H next. After that H, h - 1 right steps and v down steps are left.
            long block = h > 0 ? choose[h - 1 + v][v] : 0;
            if (rest <= block) {
                out.append('H');
                h--;
            } else {
                rest -= block;
                out.append('V');
                v--;
            }
        }
        return out.toString();
    }
}
