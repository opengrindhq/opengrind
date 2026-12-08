class Solution {
    public int[][] flipAndInvertImage(int[][] image) {
        int n = image.length;
        int[][] result = new int[n][];
        for (int i = 0; i < n; i++) {
            int[] row = image[i].clone();
            int left = 0;
            int right = row.length - 1;
            while (left <= right) {
                int a = row[left];
                int b = row[right];
                row[left] = 1 - b;
                row[right] = 1 - a;
                left++;
                right--;
            }
            result[i] = row;
        }
        return result;
    }
}
