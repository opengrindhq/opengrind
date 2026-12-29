class Solution {
    public double[] trainSoftmax(double[][] features, int[] labels, int classes, int steps, double rate) {
        int n = features.length;
        int d = features[0].length;
        double[][] w = new double[classes][d];
        double[] losses = new double[steps];
        for (int s = 0; s < steps; s++) {
            double[][] slopeSum = gradientSum(features, labels, w);
            for (int c = 0; c < classes; c++)
                for (int k = 0; k < d; k++)
                    w[c][k] -= rate * slopeSum[c][k] / n;
            losses[s] = meanLoss(features, labels, w);
        }
        return losses;
    }

    private double[] scores(double[][] w, double[] x) {
        double[] score = new double[w.length];
        for (int c = 0; c < w.length; c++)
            for (int k = 0; k < x.length; k++) score[c] += w[c][k] * x[k];
        return score;
    }

    private double largest(double[] score) {
        double top = score[0];
        for (double s : score) top = Math.max(top, s);
        return top;
    }

    private double[][] gradientSum(double[][] features, int[] labels, double[][] w) {
        int classes = w.length;
        double[][] grad = new double[classes][w[0].length];
        for (int i = 0; i < features.length; i++) {
            double[] x = features[i];
            double[] score = scores(w, x);
            double top = largest(score);
            double[] power = new double[classes];
            double total = 0.0;
            for (int c = 0; c < classes; c++) {
                power[c] = Math.exp(score[c] - top);
                total += power[c];
            }
            for (int c = 0; c < classes; c++) {
                double share = power[c] / total;
                double truth = c == labels[i] ? 1.0 : 0.0;
                double error = share - truth;
                for (int k = 0; k < x.length; k++) grad[c][k] += error * x[k];
            }
        }
        return grad;
    }

    private double meanLoss(double[][] features, int[] labels, double[][] w) {
        double lossSum = 0.0;
        for (int i = 0; i < features.length; i++) {
            double[] score = scores(w, features[i]);
            double top = largest(score);
            double total = 0.0;
            for (double s : score) {
                double below = s - top;
                total += Math.exp(below);  // the largest is e^0 = 1, so none overflows
            }
            double gap = top - score[labels[i]];  // how far the true class is under the largest score
            double rowLoss = gap + Math.log(total);
            lossSum += rowLoss;
        }
        return lossSum / features.length;
    }
}
