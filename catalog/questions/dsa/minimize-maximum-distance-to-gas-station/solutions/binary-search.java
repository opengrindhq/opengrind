class Solution {
    public double minMaxDistance(int[] positions, int k) {
        double low = 0, high = positions[positions.length - 1] - positions[0];
        for (int iter = 0; iter < 100; iter++) {
            double mid = (low + high) / 2;
            long needed = 0;
            for (int i = 1; i < positions.length; i++)
                needed += (long) Math.ceil((positions[i] - positions[i - 1]) / mid) - 1;
            if (needed <= k) high = mid;
            else low = mid;
        }
        return high;
    }
}
