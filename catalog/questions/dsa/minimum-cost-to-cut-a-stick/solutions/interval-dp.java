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
        for (int gap = 2; gap < m; gap++) {
            for (int i = 0; i + gap < m; i++) {
                int j = i + gap;
                int piece = points[j] - points[i];
                int cheapest = Integer.MAX_VALUE;
                for (int k = i + 1; k < j; k++) {  // the cut made first in this piece
                    int left = cost[i][k];
                    int right = cost[k][j];
                    int total = piece + left + right;
                    if (total < cheapest) {
                        cheapest = total;
                    }
                }
                cost[i][j] = cheapest;
            }
        }
        return cost[0][m - 1];
    }
}
