class Solution {
    public double new21Game(int n, int k, int maxPts) {
        if (k == 0) {
            return 1.0;
        }
        // chance[t] is the chance that her total is ever t.
        double[] chance = new double[n + 1];
        chance[0] = 1.0;
        double answer = 0.0;
        for (int t = 1; t <= n; t++) {
            double total = 0.0;
            for (int step = 1; step <= maxPts; step++) {
                int back = t - step;
                if (0 <= back && back < k) {
                    total += chance[back];
                }
            }
            chance[t] = total / maxPts;
            if (t >= k) {
                answer += chance[t];
            }
        }
        return answer;
    }
}
