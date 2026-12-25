class Solution {
    public boolean checkValidCuts(int n, int[][] rectangles) {
        return linesBetween(rectangles, 0, 2) >= 2 || linesBetween(rectangles, 1, 3) >= 2;
    }

    // Count the places along one direction where a line fits: every earlier block has ended by the time the next one starts.
    private int linesBetween(int[][] rectangles, int lo, int hi) {
        int[][] blocks = rectangles.clone();
        Arrays.sort(blocks, (a, b) -> Integer.compare(a[lo], b[lo]));
        int places = 0;
        int furthest = blocks[0][hi];
        for (int i = 1; i < blocks.length; i++) {
            int start = blocks[i][lo], reached = furthest;
            if (start >= reached) places++;
            furthest = Math.max(reached, blocks[i][hi]);
        }
        return places;
    }
}
