class Solution {
    public int countTrapezoids(int[][] points) {
        final long MOD = 1000000007L;
        Map<Integer, Long> rows = new HashMap<>(); // y-coordinate -> how many points share it
        for (int[] p : points) {
            rows.merge(p[1], 1L, Long::sum);
        }
        long total = 0;
        long seen = 0; // sides on the rows already passed
        for (int row : rows.keySet()) {
            long count = rows.get(row);
            long sides = count * (count - 1) / 2;
            long made = sides % MOD * seen;
            total = (total + made) % MOD;
            seen += sides;
        }
        return (int) total;
    }
}
