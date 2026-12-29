class Solution {
    public long maxSpending(int[][] values) {
        int count = 0;
        for (int[] row : values) count += row.length;
        int[] ordered = new int[count];
        int k = 0;
        for (int[] row : values)
            for (int value : row) ordered[k++] = value;
        Arrays.sort(ordered);
        long total = 0;
        long day = 0;
        for (int value : ordered) {
            day++; // smallest value on day 1
            long paid = value * day;
            total += paid;
        }
        return total;
    }
}
