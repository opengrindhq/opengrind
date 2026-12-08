class Solution {
    public int commonElement(int[][] matrix) {
        Map<Integer, Integer> counts = new HashMap<>();
        int rows = matrix.length;
        for (int[] row : matrix) {
            Set<Integer> seen = new HashSet<>();
            for (int value : row) seen.add(value);
            for (int value : seen) {
                int c = counts.merge(value, 1, Integer::sum);
                if (c == rows) return value;
            }
        }
        return -1;
    }
}
