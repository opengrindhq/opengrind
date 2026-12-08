class Solution {
    public long getDescentPeriods(int[] prices) {
        long total = 0;
        long run = 0;
        for (int i = 0; i < prices.length; i++) {
            if (i > 0 && prices[i - 1] - prices[i] == 1) {
                run++;
            } else {
                run = 1;
            }
            total += run;
        }
        return total;
    }
}
