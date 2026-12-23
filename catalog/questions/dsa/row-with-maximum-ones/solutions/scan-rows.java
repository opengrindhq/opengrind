class Solution {
    public int[] rowAndMaximumOnes(int[][] mat) {
        int bestIndex = 0;
        int bestCount = -1;
        for (int index = 0; index < mat.length; index++) {
            int count = 0;
            for (int value : mat[index]) {
                count += value;
            }
            if (count > bestCount) {
                bestIndex = index;
                bestCount = count;
            }
        }
        return new int[] {bestIndex, bestCount};
    }
}
