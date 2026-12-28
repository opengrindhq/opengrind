class Solution {
    public int maximumEnergy(int[] energy, int k) {
        int n = energy.length;
        int[] totals = energy.clone();
        for (int i = n - k - 1; i >= 0; i--) {
            int gain = energy[i];
            int ahead = i + k;
            int rest = totals[ahead];
            totals[i] = gain + rest;
        }
        int best = totals[0];
        for (int t : totals) {
            best = Math.max(best, t);
        }
        return best;
    }
}
