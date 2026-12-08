class Solution {
    public boolean checkValidCuts(int n, int[][] rectangles) {
        return linesBetween(rectangles, 0, 2) >= 2 || linesBetween(rectangles, 1, 3) >= 2;
    }

    // Count the places along one direction where a line fits: every block so far ends before the next one starts.
    private int linesBetween(int[][] rectangles, int lo, int hi) {
        int[][] blocks = rectangles.clone();
        Arrays.sort(blocks, (a, b) -> Integer.compare(a[lo], b[lo]));
        int furthest = blocks[0][hi];
        int places = 0;
        for (int i = 1; i < blocks.length; i++) {
            if (blocks[i][lo] >= furthest) places++;
            furthest = Math.max(furthest, blocks[i][hi]);
        }
        return places;
    }
}
