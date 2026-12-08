class Solution {
    public long maxSpending(int[][] values) {
        int count = 0;
        for (int[] row : values) count += row.length;
        long[] prices = new long[count];
        int k = 0;
        for (int[] row : values)
            for (int v : row) prices[k++] = v;
        Arrays.sort(prices);
        long total = 0;
        for (int i = 0; i < count; i++) total += prices[i] * (i + 1);
        return total;
    }
}
