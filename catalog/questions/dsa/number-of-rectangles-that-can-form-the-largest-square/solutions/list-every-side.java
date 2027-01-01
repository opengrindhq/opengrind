class Solution {
    public int countGoodRectangles(int[][] rectangles) {
        int[] sides = new int[rectangles.length];
        for (int i = 0; i < rectangles.length; i++) {
            int side = Math.min(rectangles[i][0], rectangles[i][1]);
            sides[i] = side;
        }
        int best = 0;
        for (int side : sides) {
            best = Math.max(best, side);
        }
        int count = 0;
        for (int side : sides) {
            if (side == best) {
                count++;
            }
        }
        return count;
    }
}
