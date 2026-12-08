class Solution {
    public int minSwapsToGroup(int[] data) {
        int t = 0;
        for (int x : data) t += x;
        int ones = 0;
        for (int i = 0; i < t; i++) ones += data[i];
        int best = t - ones;
        for (int i = t; i < data.length; i++) {
            ones += data[i] - data[i - t];
            best = Math.min(best, t - ones);
        }
        return best;
    }
}
