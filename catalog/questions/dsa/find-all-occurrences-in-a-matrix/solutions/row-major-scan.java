class Solution {
    public List<List<Integer>> findOccurrences(int[][] matrix, int target) {
        List<List<Integer>> result = new ArrayList<>();
        for (int r = 0; r < matrix.length; r++) {
            for (int c = 0; c < matrix[r].length; c++) {
                if (matrix[r][c] == target) {
                    result.add(Arrays.asList(r, c));
                }
            }
        }
        return result;
    }
}
