class Solution {
    public boolean isRectangleCover(int[][] rectangles) {
        long area = 0;
        int left = Integer.MAX_VALUE, bottom = Integer.MAX_VALUE;
        int right = Integer.MIN_VALUE, top = Integer.MIN_VALUE;
        for (int[] r : rectangles) {
            area += (long) (r[2] - r[0]) * (r[3] - r[1]);
            left = Math.min(left, r[0]);
            bottom = Math.min(bottom, r[1]);
            right = Math.max(right, r[2]);
            top = Math.max(top, r[3]);
        }
        long boxArea = (long) (right - left) * (top - bottom);
        if (area != boxArea) return false;
        int n = rectangles.length;
        for (int i = 0; i < n - 1; i++) {
            int ax1 = rectangles[i][0], ay1 = rectangles[i][1], ax2 = rectangles[i][2], ay2 = rectangles[i][3];
            for (int j = i + 1; j < n; j++) {
                int bx1 = rectangles[j][0], by1 = rectangles[j][1], bx2 = rectangles[j][2], by2 = rectangles[j][3];
                if (ax1 < bx2 && bx1 < ax2 && ay1 < by2 && by1 < ay2) return false;
            }
        }
        return true;
    }
}
