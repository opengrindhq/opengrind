class Solution {
    public int[][] diagonalSort(int[][] mat) {
        int m = mat.length;
        int n = mat[0].length;
        Map<Integer, List<Integer>> diagonals = new HashMap<>();

        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int key = r - c;
                diagonals.computeIfAbsent(key, k -> new ArrayList<>()).add(mat[r][c]);
            }
        }

        for (List<Integer> list : diagonals.values()) {
            Collections.sort(list);
        }

        Map<Integer, Integer> indices = new HashMap<>();
        int[][] result = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int key = r - c;
                int idx = indices.getOrDefault(key, 0);
                result[r][c] = diagonals.get(key).get(idx);
                indices.put(key, idx + 1);
            }
        }

        return result;
    }
}
