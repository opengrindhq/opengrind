class Solution {
    public int[] rowAndMaximumOnes(int[][] mat) {
        int bestIndex = 0;
        int bestCount = -1;
        for (int row = 0; row < mat.length; row++) {
            int count = 0;
            for (int value : mat[row]) {
                count += value;
            }
            if (count > bestCount) {
                bestIndex = row;
                bestCount = count;
            }
        }
        return new int[] {bestIndex, bestCount};
    }
}
