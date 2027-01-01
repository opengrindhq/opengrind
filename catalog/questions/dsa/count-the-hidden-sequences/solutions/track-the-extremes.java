class Solution {
    public int numberOfArrays(int[] differences, int lower, int upper) {
        long total = 0, low = 0, high = 0;
        for (int step : differences) {
            total += step;
            low = Math.min(low, total);
            high = Math.max(high, total);
        }
        // Any smaller first value sinks below lower, and any larger one climbs above upper.
        long lowestFirst = lower - low;
        long highestFirst = upper - high;
        long ways = highestFirst - lowestFirst + 1;
        return (int) Math.max(0, ways);
    }
}
