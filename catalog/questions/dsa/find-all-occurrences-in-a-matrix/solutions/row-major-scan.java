class Solution {
    public List<List<Integer>> findOccurrences(int[][] matrix, int target) {
        List<List<Integer>> result = new ArrayList<>();
        for (int r = 0; r < matrix.length; r++) {
            for (int c = 0; c < matrix[r].length; c++) {
                int value = matrix[r][c];
                if (value == target) {
                    result.add(Arrays.asList(r, c));
                }
            }
        }
        return result;
    }
}
