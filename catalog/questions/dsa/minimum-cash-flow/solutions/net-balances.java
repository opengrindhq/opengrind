class Solution {
    public int minCashFlow(int[][] money) {
        int n = money.length;
        int[] balance = new int[n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                // Person i owes person j: out of one balance, into the other.
                balance[i] -= money[i][j];
                balance[j] += money[i][j];
            }
        }
        int total = 0;
        for (int person = 0; person < n; person++) {
            if (balance[person] > 0) total += balance[person];
        }
        return total;
    }
}
