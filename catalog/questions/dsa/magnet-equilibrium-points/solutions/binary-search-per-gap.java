class Solution {
    public double[] magnetEquilibria(int[] positions) {
        int n = positions.length;
        double[] result = new double[Math.max(0, n - 1)];
        for (int i = 0; i + 1 < n; i++) {
            double lo = positions[i], hi = positions[i + 1];
            for (int it = 0; it < 50; it++) {
                double mid = (lo + hi) / 2;
                double left = 0, right = 0;
                for (int j = 0; j <= i; j++) left += 1 / (mid - positions[j]);
                for (int j = i + 1; j < n; j++) right += 1 / (positions[j] - mid);
                if (left > right) lo = mid; else hi = mid;
            }
            result[i] = (lo + hi) / 2;
        }
        return result;
    }
}
