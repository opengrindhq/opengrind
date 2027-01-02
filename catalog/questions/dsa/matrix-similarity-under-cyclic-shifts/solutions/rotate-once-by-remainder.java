class Solution {
    public boolean areSimilar(int[][] mat, int k) {
        for (int i = 0; i < mat.length; i++) {
            int[] row = mat[i];
            int cols = row.length;
            int leftOver = k % cols;  // a full turn of cols shifts changes nothing
            int shift = leftOver;
            if (i % 2 == 1) {
                shift = (cols - leftOver) % cols;  // right by leftOver is left by the rest of the turn
            }
            for (int j = 0; j < cols; j++) {
                int source = (j + shift) % cols;
                if (row[source] != row[j]) {
                    return false;
                }
            }
        }
        return true;
    }
}
