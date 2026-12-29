class Solution {
    public long getDescentPeriods(int[] prices) {
        long total = 0;
        for (int i = 0; i < prices.length; i++) {
            int j = i + 1;
            while (j < prices.length && prices[j - 1] - prices[j] == 1) {
                j++;
            }
            int found = j - i;
            total += found;
        }
        return total;
    }
}
