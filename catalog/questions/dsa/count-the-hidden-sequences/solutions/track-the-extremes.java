class Solution {
    public int numberOfArrays(int[] differences, int lower, int upper) {
        long total = 0, low = 0, high = 0;
        for (int step : differences) {
            total += step;
            low = Math.min(low, total);
            high = Math.max(high, total);
        }
        long ways = (upper - high) - (lower - low) + 1;
        return (int) Math.max(0, ways);
    }
}
