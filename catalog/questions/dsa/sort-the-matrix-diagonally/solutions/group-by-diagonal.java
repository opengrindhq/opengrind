class Solution {
    public int[][] diagonalSort(int[][] mat) {
        int m = mat.length;
        int n = mat[0].length;
        Map<Integer, List<Integer>> diagonals = new HashMap<>();
        collect(mat, diagonals);
        order(diagonals);

        Map<Integer, Integer> indices = new HashMap<>();
        int[][] result = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int key = r - c;
                int idx = indices.getOrDefault(key, 0);
                int value = diagonals.get(key).get(idx);
                indices.put(key, idx + 1);
                result[r][c] = value;
            }
        }

        return result;
    }

    private void collect(int[][] mat, Map<Integer, List<Integer>> groups) {
        for (int r = 0; r < mat.length; r++) {
            for (int c = 0; c < mat[0].length; c++) {
                int key = r - c;  // the same for every cell on one diagonal
                groups.computeIfAbsent(key, k -> new ArrayList<>()).add(mat[r][c]);
            }
        }
    }

    private void order(Map<Integer, List<Integer>> diagonals) {
        for (List<Integer> d : diagonals.values()) {
            Collections.sort(d);  // smallest first, read from the front by index
        }
    }
}
