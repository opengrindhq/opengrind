class Solution {
    public int[][] flipAndInvertImage(int[][] image) {
        int n = image.length;
        int[][] result = new int[n][];
        for (int r = 0; r < n; r++) {
            result[r] = image[r].clone();
            int[] row = result[r];
            int left = 0, right = row.length - 1;
            while (left <= right) { // equal on the middle cell, which still needs inverting
                int first = row[left], last = row[right];
                row[left] = 1 - last;
                row[right] = 1 - first;
                left++;
                right--;
            }
        }
        return result;
    }
}
