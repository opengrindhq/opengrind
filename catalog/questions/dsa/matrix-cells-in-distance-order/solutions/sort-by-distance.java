class Solution {
    public List<List<Integer>> allCellsDistOrder(int rows, int cols, int rCenter, int cCenter) {
        List<int[]> cells = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int distance = Math.abs(r - rCenter) + Math.abs(c - cCenter);
                cells.add(new int[] {distance, r, c});
            }
        }
        // Nearest first. The sort is stable, so cells at the same distance stay in row order.
        cells.sort((a, b) -> Integer.compare(a[0], b[0]));
        List<List<Integer>> answer = new ArrayList<>();
        for (int[] cell : cells) {
            int r = cell[1];
            int c = cell[2];
            answer.add(Arrays.asList(r, c));
        }
        return answer;
    }
}
