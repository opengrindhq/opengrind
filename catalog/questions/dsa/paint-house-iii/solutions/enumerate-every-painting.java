class Solution {
    private int best;

    public int minCost(int[] houses, int[][] cost, int m, int n, int target) {
        best = Integer.MAX_VALUE;
        walk(houses, cost, n, target, 0, 0, 0, 0);
        return best == Integer.MAX_VALUE ? -1 : best;
    }

    // Houses 0 to i - 1 are done: the last one has colour `previous`, and they make `count` neighborhoods for `total`.
    private void walk(int[] houses, int[][] cost, int n, int target,
                      int i, int previous, int count, int total) {
        if (i == houses.length) {
            if (count == target) best = Math.min(best, total);
            return;
        }
        for (int colour = 1; colour <= n; colour++) {
            if (houses[i] != 0 && houses[i] != colour) continue;  // already painted another colour
            int paid = houses[i] == 0 ? cost[i][colour - 1] : 0;
            walk(houses, cost, n, target, i + 1, colour, count + (colour != previous ? 1 : 0), total + paid);
        }
    }
}
