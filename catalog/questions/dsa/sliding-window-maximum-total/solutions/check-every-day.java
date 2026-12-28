class Solution {
    public long maxTotal(int days, int window, long[] costs) {
        long total = 0;
        for (int start = 0; start < days; start++) {
            int end = start + window - 1; // this day's range is start..end
            int pick = start; // position of the costliest seen in the range
            for (int i = start + 1; i <= end; i++) {
                if (costs[i] > costs[pick]) pick = i;
            }
            total += costs[pick];
        }
        return total;
    }
}
