import java.util.Arrays;

class Solution {
    private int[][] coins;
    private int[] values; // The numbers on this route so far.
    private int best;

    public int maximumAmount(int[][] coins) {
        this.coins = coins;
        values = new int[coins.length + coins[0].length - 1];
        best = Integer.MIN_VALUE;
        walk(0, 0);
        return best;
    }

    private void walk(int i, int j) {
        int m = coins.length, n = coins[0].length;
        values[i + j] = coins[i][j];
        if (i == m - 1 && j == n - 1) {
            int[] ordered = values.clone();
            Arrays.sort(ordered);
            int total = 0;
            for (int x : ordered) total += x;
            // Stop the two robbers who take the most.
            for (int k = 0; k < 2 && k < ordered.length; k++) {
                if (ordered[k] < 0) total -= ordered[k];
            }
            best = Math.max(best, total);
        }
        if (i + 1 < m) walk(i + 1, j);
        if (j + 1 < n) walk(i, j + 1);
    }
}
