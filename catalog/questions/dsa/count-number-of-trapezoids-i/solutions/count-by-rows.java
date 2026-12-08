class Solution {
    public int countTrapezoids(int[][] points) {
        long mod = 1000000007L;
        Map<Integer, Long> rows = new HashMap<>();
        for (int[] p : points) {
            rows.merge(p[1], 1L, Long::sum);
        }
        long total = 0;
        long seen = 0;
        for (long c : rows.values()) {
            long pairs = c * (c - 1) / 2;
            total = (total + pairs % mod * seen) % mod;
            seen += pairs;
        }
        return (int) total;
    }
}
