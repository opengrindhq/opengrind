class Solution {
    public int maxStarSum(int[] vals, int[][] edges, int k) {
        int n = vals.length;
        int[] degree = new int[n];
        for (int[] e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
        }
        int[][] around = new int[n][];  // the values of each node's neighbours
        for (int i = 0; i < n; i++) around[i] = new int[degree[i]];
        int[] filled = new int[n];
        for (int[] e : edges) {
            around[e[0]][filled[e[0]]++] = vals[e[1]];
            around[e[1]][filled[e[1]]++] = vals[e[0]];
        }
        long best = Long.MIN_VALUE;
        for (int c = 0; c < n; c++) {
            // Only positive neighbours can raise the sum, and a star takes the largest of them.
            int[] positive = Arrays.stream(around[c]).filter(v -> v > 0).sorted().toArray();
            int taken = Math.min(k, positive.length);  // how many the star takes
            long total = vals[c];
            // Java sorts from smallest to largest, so the largest values are at the end.
            for (int i = 0; i < taken; i++) total += positive[positive.length - 1 - i];
            best = Math.max(best, total);
        }
        return (int) best;
    }
}
