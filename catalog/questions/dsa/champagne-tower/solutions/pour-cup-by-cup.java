class Solution {
    public double champagneTower(int poured, int queryRow, int queryGlass) {
        double[][] glasses = new double[queryRow + 1][];
        for (int r = 0; r <= queryRow; r++) glasses[r] = new double[r + 1];
        for (int cup = 1; cup <= poured; cup++) {
            glasses[0][0] += 1.0;
            // Settle from the top down: every glass over one cup passes its extra on.
            for (int r = 0; r < queryRow; r++) {
                for (int c = 0; c <= r; c++) {
                    double extra = glasses[r][c] - 1.0;
                    if (extra > 0) {
                        double half = extra / 2;
                        glasses[r][c] = 1.0;
                        glasses[r + 1][c] += half;
                        glasses[r + 1][c + 1] += half;
                    }
                }
            }
        }
        return Math.min(1.0, glasses[queryRow][queryGlass]);
    }
}
