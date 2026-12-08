class Solution {
    public double[] dft(double[] x) {
        int n = x.length;
        double[] out = new double[2 * n];
        for (int k = 0; k < n; k++) {
            for (int t = 0; t < n; t++) {
                double angle = -2 * Math.PI * k * t / n;
                out[2 * k] += x[t] * Math.cos(angle);
                out[2 * k + 1] += x[t] * Math.sin(angle);
            }
        }
        return out;
    }
}
