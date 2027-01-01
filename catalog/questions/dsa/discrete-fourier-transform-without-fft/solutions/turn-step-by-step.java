class Solution {
    public double[] dft(double[] x) {
        int n = x.length;
        double[] out = new double[2 * n];
        for (int k = 0; k < n; k++) {
            // One turn for this output: k parts of a circle cut into n, clockwise.
            double turnRe = Math.cos(-2 * Math.PI * k / n);
            double turnIm = Math.sin(-2 * Math.PI * k / n);
            double totalRe = 0;
            double totalIm = 0;
            for (int t = 0; t < n; t++) {
                double re = x[t];
                double im = 0;
                for (int i = 0; i < t; i++) {
                    double oldRe = re;
                    re = oldRe * turnRe - im * turnIm;
                    im = oldRe * turnIm + im * turnRe;
                }
                totalRe += re;
                totalIm += im;
            }
            out[2 * k] = totalRe;
            out[2 * k + 1] = totalIm;
        }
        return out;
    }
}
