class Solution {
    public int countCopies(int[] original, int[][] bounds) {
        long low = bounds[0][0];
        long high = bounds[0][1];
        for (int i = 1; i < original.length; i++) {
            long shift = (long) original[i] - original[0];
            long firstLow = bounds[i][0] - shift;
            long firstHigh = bounds[i][1] - shift;
            low = Math.max(low, firstLow);
            high = Math.min(high, firstHigh);
        }
        return (int) Math.max(0, high - low + 1);
    }
}
