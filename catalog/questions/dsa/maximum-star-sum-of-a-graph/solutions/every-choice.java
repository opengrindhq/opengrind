class Solution {
    public int maxStarSum(int[] vals, int[][] edges, int k) {
        int n = vals.length;
        List<List<Integer>> around = new ArrayList<>();  // the values of each node's neighbours
        for (int i = 0; i < n; i++) around.add(new ArrayList<>());
        for (int[] e : edges) {
            around.get(e[0]).add(vals[e[1]]);
            around.get(e[1]).add(vals[e[0]]);
        }
        long best = Long.MIN_VALUE;
        for (int c = 0; c < n; c++) {
            // Every star at c: how many neighbours it takes and its sum. The first takes none.
            List<long[]> stars = new ArrayList<>();
            stars.add(new long[] {0, vals[c]});
            for (int v : around.get(c)) {
                int size = stars.size();
                for (int i = 0; i < size; i++) {
                    long taken = stars.get(i)[0];
                    long total = stars.get(i)[1];
                    if (taken < k) stars.add(new long[] {taken + 1, total + v});
                }
            }
            for (long[] star : stars) best = Math.max(best, star[1]);
        }
        return (int) best;
    }
}
