class Solution {
    public int countTrapezoids(int[][] points) {
        final long MOD = 1000000007L;
        Map<Integer, Long> rows = new HashMap<>(); // y-coordinate -> how many points share it
        for (int[] p : points) {
            rows.merge(p[1], 1L, Long::sum);
        }
        int n = rows.size();
        int[] ys = new int[n];
        long[] sides = new long[n]; // sides[i] is how many sides row ys[i] gives
        int k = 0;
        for (int row : rows.keySet()) {
            long count = rows.get(row);
            ys[k] = row;
            sides[k] = count * (count - 1) / 2;
            k++;
        }
        long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long made = sides[i] % MOD * sides[j];
                total = (total + made) % MOD;
            }
        }
        return (int) total;
    }
}
