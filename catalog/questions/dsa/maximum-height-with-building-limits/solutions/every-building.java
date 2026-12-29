class Solution {
    public int maxBuilding(int n, int[][] restrictions) {
        // Building 1 is fixed at height 0, so it joins the limits as well.
        int[][] limits = new int[restrictions.length + 1][];
        limits[0] = new int[]{1, 0};
        for (int k = 0; k < restrictions.length; k++) limits[k + 1] = restrictions[k];
        long best = 0;
        for (int i = 1; i <= n; i++) {
            // Walking away from a limited building, the row can climb by at most 1 at each step.
            long height = Long.MAX_VALUE;
            for (int[] pair : limits) {
                int building = pair[0], limit = pair[1];
                long allowed = (long) limit + Math.abs(i - building);
                height = Math.min(height, allowed);
            }
            best = Math.max(best, height);
        }
        return (int) best;
    }
}
