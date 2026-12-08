class Solution {
    public int numberOfBoomerangs(int[][] points) {
        int total = 0;
        for (int[] a : points) {
            HashMap<Long, Integer> groups = new HashMap<>();
            for (int[] b : points) {
                long dx = a[0] - b[0], dy = a[1] - b[1];
                groups.merge(dx * dx + dy * dy, 1, Integer::sum);
            }
            // Each group of m equally distant points gives m * (m - 1) ordered pairs.
            for (int m : groups.values()) {
                total += m * (m - 1);
            }
        }
        return total;
    }
}
