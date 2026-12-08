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
            Arrays.sort(around[c]);  // ascending, so the largest values are at the end
            // Only positive neighbours raise the sum, and the largest ones come first.
            long total = vals[c];
            int taken = 0;
            for (int i = around[c].length - 1; i >= 0 && taken < k && around[c][i] > 0; i--) {
                total += around[c][i];
                taken++;
            }
            best = Math.max(best, total);
        }
        return (int) best;
    }
}
