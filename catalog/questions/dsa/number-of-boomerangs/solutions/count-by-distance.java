class Solution {
    public int numberOfBoomerangs(int[][] points) {
        int total = 0;
        for (int[] a : points) {
            HashMap<Integer, Integer> groups = new HashMap<>();
            for (int[] b : points) {
                int dx = a[0] - b[0], dy = a[1] - b[1];
                int d = dx * dx + dy * dy;
                groups.merge(d, 1, Integer::sum);
            }
            // A group of m equally distant points gives m * (m - 1) ordered pairs.
            int pairs = 0;
            for (int m : groups.values()) {
                pairs += m * (m - 1);
            }
            total += pairs;
        }
        return total;
    }
}
