class Solution {
    public int[] countRectangles(int[][] rectangles, int[][] points) {
        int[] result = new int[points.length];
        for (int j = 0; j < points.length; j++) {
            int x = points[j][0], y = points[j][1];
            int count = 0;
            for (int[] rectangle : rectangles) {
                int length = rectangle[0], height = rectangle[1];
                if (x <= length && y <= height) count++;
            }
            result[j] = count;
        }
        return result;
    }
}
