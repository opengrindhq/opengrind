class Solution {
    public int rowWithMostOnes(int[][] mat) {
        int bestRow = -1, bestOnes = 0;
        for (int r = 0; r < mat.length; r++) {
            int ones = 0;
            for (int cell : mat[r]) ones += cell;
            if (ones > bestOnes) {
                bestRow = r;
                bestOnes = ones;
            }
        }
        return bestRow;
    }
}
