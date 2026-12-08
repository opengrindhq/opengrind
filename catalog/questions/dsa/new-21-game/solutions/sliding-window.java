class Solution {
    public double new21Game(int n, int k, int maxPts) {
        if (k == 0 || n >= k + maxPts - 1) {
            return 1.0;
        }
        double[] chance = new double[n + 1];
        chance[0] = 1.0;
        double window = 1.0;
        double answer = 0.0;
        for (int t = 1; t <= n; t++) {
            chance[t] = window / maxPts;
            if (t < k) {
                window += chance[t];
            } else {
                answer += chance[t];
            }
            if (t - maxPts >= 0) {
                window -= chance[t - maxPts];
            }
        }
        return answer;
    }
}
