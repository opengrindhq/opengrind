class Solution {
    public int twoCitySchedCost(int[][] costs) {
        int n = costs.length / 2;
        // Start with everyone in city B, then move the n candidates whose move to city A costs the least extra.
        int total = 0;
        int[] extra = new int[costs.length];
        for (int i = 0; i < costs.length; i++) {
            total += costs[i][1];
            extra[i] = costs[i][0] - costs[i][1];
        }
        Arrays.sort(extra);
        for (int i = 0; i < n; i++) {
            total += extra[i];
        }
        return total;
    }
}
