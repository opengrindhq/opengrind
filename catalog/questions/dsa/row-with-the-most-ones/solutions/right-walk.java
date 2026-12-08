class Solution {
    public int rowWithMostOnes(int[][] mat) {
        int bestRow = -1, bestOnes = 0;
        for (int r = 0; r < mat.length; r++) {
            int[] row = mat[r];
            int width = row.length;
            int j = width - bestOnes - 1;
            if (j < 0 || row[j] == 0) continue;
            int ones = bestOnes + 1;
            while (ones < width && row[width - ones - 1] == 1) ones++;
            bestRow = r;
            bestOnes = ones;
        }
        return bestRow;
    }
}
