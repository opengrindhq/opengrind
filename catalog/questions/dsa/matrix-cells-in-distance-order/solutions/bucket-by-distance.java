class Solution {
    public List<List<Integer>> allCellsDistOrder(int rows, int cols, int rCenter, int cCenter) {
        // The largest possible distance is corner to corner: rows - 1 plus cols - 1 steps.
        List<List<List<Integer>>> buckets = new ArrayList<>();
        for (int d = 0; d < rows + cols - 1; d++) {
            buckets.add(new ArrayList<>());
        }
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int rowGap = Math.abs(r - rCenter);
                int colGap = Math.abs(c - cCenter);
                int distance = rowGap + colGap;
                buckets.get(distance).add(Arrays.asList(r, c));
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        for (List<List<Integer>> bucket : buckets) {
            answer.addAll(bucket);
        }
        return answer;
    }
}
