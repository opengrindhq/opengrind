class Solution {
    public double[] trainSoftmax(double[][] features, int[] labels, int classes, int steps, double rate) {
        int n = features.length;
        int d = features[0].length;
        double[][] w = new double[classes][d];
        double[] losses = new double[steps];
        for (int s = 0; s < steps; s++) {
            double[][] grad = new double[classes][d];
            for (int i = 0; i < n; i++) {
                double[] x = features[i];
                double[] z = scores(w, x, classes, d);
                double m = maxOf(z);
                double[] e = new double[classes];
                double total = 0.0;
                for (int c = 0; c < classes; c++) {
                    e[c] = Math.exp(z[c] - m);
                    total += e[c];
                }
                for (int c = 0; c < classes; c++) {
                    double err = e[c] / total - (c == labels[i] ? 1.0 : 0.0);
                    for (int k = 0; k < d; k++) grad[c][k] += err * x[k];
                }
            }
            for (int c = 0; c < classes; c++)
                for (int k = 0; k < d; k++)
                    w[c][k] -= rate * grad[c][k] / n;
            double lossSum = 0.0;
            for (int i = 0; i < n; i++) {
                double[] z = scores(w, features[i], classes, d);
                double m = maxOf(z);
                double total = 0.0;
                for (int c = 0; c < classes; c++) total += Math.exp(z[c] - m);
                lossSum += m + Math.log(total) - z[labels[i]];
            }
            losses[s] = lossSum / n;
        }
        return losses;
    }

    private double[] scores(double[][] w, double[] x, int classes, int d) {
        double[] z = new double[classes];
        for (int c = 0; c < classes; c++)
            for (int k = 0; k < d; k++) z[c] += w[c][k] * x[k];
        return z;
    }

    private double maxOf(double[] z) {
        double m = z[0];
        for (double v : z) m = Math.max(m, v);
        return m;
    }
}
