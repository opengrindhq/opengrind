class Solution {
    public double champagneTower(int poured, int queryRow, int queryGlass) {
        double[] inflow = {poured};
        for (int r = 0; r < queryRow; r++) {
            double[] outflow = new double[inflow.length + 1];
            for (int c = 0; c < inflow.length; c++) {
                double half = Math.max(0.0, inflow[c] - 1.0) / 2;
                outflow[c] += half;
                outflow[c + 1] += half;
            }
            inflow = outflow;
        }
        return Math.min(1.0, inflow[queryGlass]);
    }
}
