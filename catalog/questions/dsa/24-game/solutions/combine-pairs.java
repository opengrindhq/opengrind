class Solution {
    public boolean judgePoint24(int[] cards) {
        double[] values = new double[cards.length];
        for (int i = 0; i < cards.length; i++) values[i] = cards[i];
        return canReach24(values);
    }

    private boolean canReach24(double[] values) {
        if (values.length == 1) return Math.abs(values[0] - 24) < 1e-6;
        for (int i = 0; i < values.length; i++) {
            for (int j = 0; j < values.length; j++) {
                if (i == j) continue;
                double a = values[i], b = values[j];
                List<Double> results = new ArrayList<>();
                results.add(a + b);
                results.add(a - b);
                results.add(a * b);
                if (Math.abs(b) > 1e-9) results.add(a / b);
                for (double result : results) {
                    double[] rest = new double[values.length - 1];
                    int m = 0;
                    for (int k = 0; k < values.length; k++) {
                        if (k != i && k != j) rest[m++] = values[k];
                    }
                    rest[m] = result;
                    if (canReach24(rest)) return true;
                }
            }
        }
        return false;
    }
}
