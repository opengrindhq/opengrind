class Solution {
    public boolean areSimilar(int[][] mat, int k) {
        int[][] now = new int[mat.length][];
        for (int i = 0; i < mat.length; i++) {
            now[i] = mat[i].clone();
        }
        for (int rounds = 1; rounds <= k; rounds++) {
            for (int i = 0; i < now.length; i++) {
                int[] row = now[i];
                int last = row.length - 1;
                if (i % 2 == 0) {
                    int first = row[0];  // the first value goes round to the end
                    System.arraycopy(row, 1, row, 0, last);
                    row[last] = first;
                } else {
                    int end = row[last];  // the last value goes round to the front
                    System.arraycopy(row, 0, row, 1, last);
                    row[0] = end;
                }
            }
        }
        return java.util.Arrays.deepEquals(now, mat);
    }
}
