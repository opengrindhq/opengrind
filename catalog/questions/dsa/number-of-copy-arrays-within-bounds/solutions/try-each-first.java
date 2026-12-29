class Solution {
    public int countCopies(int[] original, int[][] bounds) {
        int count = 0;
        for (int first = bounds[0][0]; first <= bounds[0][1]; first++) {
            int moved = first - original[0];
            boolean fits = true;
            for (int i = 0; i < original.length; i++) {
                int value = original[i] + moved;
                if (value < bounds[i][0] || value > bounds[i][1]) {
                    fits = false;
                    break;
                }
            }
            if (fits) count++;
        }
        return count;
    }
}
