class Solution {
    public int minCashFlow(int[][] money) {
        int n = money.length;
        int[] balance = new int[n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                balance[i] -= money[i][j];
                balance[j] += money[i][j];
            }
        }
        int total = 0;
        for (int b : balance) {
            if (b > 0) total += b;
        }
        return total;
    }
}
