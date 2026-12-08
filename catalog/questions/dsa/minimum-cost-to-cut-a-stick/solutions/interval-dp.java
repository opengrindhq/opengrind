class Solution {
    public int minCost(int n, int[] cuts) {
        int m = cuts.length + 2;
        int[] points = new int[m];
        for (int i = 0; i < cuts.length; i++) points[i + 1] = cuts[i];
        points[0] = 0;
        points[m - 1] = n;
        Arrays.sort(points);
        // cost[i][j]: least cost of making every cut strictly between points i and j
        int[][] cost = new int[m][m];
        for (int length = 2; length < m; length++)
            for (int i = 0; i + length < m; i++) {
                int j = i + length;
                int cheapestInner = Integer.MAX_VALUE;
                for (int k = i + 1; k < j; k++)
                    cheapestInner = Math.min(cheapestInner, cost[i][k] + cost[k][j]);
                cost[i][j] = cheapestInner + points[j] - points[i];
            }
        return cost[0][m - 1];
    }
}
