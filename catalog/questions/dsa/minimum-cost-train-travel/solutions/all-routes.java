class Solution {
    public int minCost(int[][] price) {
        return cheapestFrom(price, 0);
    }

    private int cheapestFrom(int[][] price, int i) {
        int n = price.length;
        if (i == n - 1) return 0;
        int cheapest = Integer.MAX_VALUE;
        for (int j = i + 1; j < n; j++) {
            cheapest = Math.min(cheapest, price[i][j] + cheapestFrom(price, j));
        }
        return cheapest;
    }
}
