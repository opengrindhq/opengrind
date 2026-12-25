class Solution {
    public int heightChecker(int[] heights) {
        int[] tally = new int[101];
        for (int seen : heights) {
            tally[seen]++;
        }
        int mismatches = 0;
        int place = 0;
        for (int height = 1; height <= 100; height++) {
            for (int c = 0; c < tally[height]; c++) {
                int expected = height;
                int current = heights[place];
                if (current != expected) mismatches++;
                place++;
            }
        }
        return mismatches;
    }
}
