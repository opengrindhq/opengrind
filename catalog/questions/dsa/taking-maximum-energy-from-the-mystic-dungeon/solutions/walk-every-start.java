class Solution {
    public int maximumEnergy(int[] energy, int k) {
        int n = energy.length;
        int best = Integer.MIN_VALUE;
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int pos = start; pos < n; pos += k) {
                total += energy[pos];
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
