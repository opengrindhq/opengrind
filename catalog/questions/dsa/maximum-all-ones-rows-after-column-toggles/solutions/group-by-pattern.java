class Solution {
    public int maxFullRows(int[][] matrix, int k) {
        Map<String, Integer> counts = new HashMap<>();
        Map<String, Integer> zeros = new HashMap<>();
        for (int[] row : matrix) {
            String key = Arrays.toString(row);
            counts.merge(key, 1, Integer::sum);
            int z = 0;
            for (int v : row) {
                if (v == 0) z++;
            }
            zeros.put(key, z);
        }
        int best = 0;
        for (Map.Entry<String, Integer> e : counts.entrySet()) {
            int z = zeros.get(e.getKey());
            if (z <= k && (k - z) % 2 == 0) {
                best = Math.max(best, e.getValue());
            }
        }
        return best;
    }
}
