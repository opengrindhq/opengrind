class Solution {
    public int maximumBags(int[] capacity, int[] rocks, int additionalRocks) {
        // How many more rocks each bag needs to be full, cheapest first.
        int n = capacity.length;
        long[] gaps = new long[n];
        for (int i = 0; i < n; i++) {
            gaps[i] = (long) capacity[i] - rocks[i];
        }
        Arrays.sort(gaps);

        long left = additionalRocks;
        int full = 0;
        for (long gap : gaps) {
            if (gap > left) break;
            left -= gap;
            full++;
        }
        return full;
    }
}
