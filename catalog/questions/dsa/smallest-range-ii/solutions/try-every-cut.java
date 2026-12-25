class Solution {
    public int smallestRangeIi(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        // Every number moving the same way leaves the spread unchanged.
        int noCut = values[n - 1] - values[0];
        int best = noCut;
        for (int ups = 1; ups < n; ups++) {
            // The first `ups` numbers go up by k, and the rest go down by k.
            int[] moved = new int[n];
            for (int j = 0; j < n; j++) {
                moved[j] = j < ups ? values[j] + k : values[j] - k;
            }
            int low = moved[0];
            int high = moved[0];
            for (int v : moved) {
                low = Math.min(low, v);
                high = Math.max(high, v);
            }
            int spread = high - low;
            best = Math.min(best, spread);
        }
        return best;
    }
}
