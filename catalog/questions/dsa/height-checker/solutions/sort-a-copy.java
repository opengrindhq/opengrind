class Solution {
    public int heightChecker(int[] heights) {
        int[] expected = heights.clone();
        Arrays.sort(expected);
        int mismatches = 0;
        for (int place = 0; place < heights.length; place++) {
            if (heights[place] != expected[place]) mismatches++;
        }
        return mismatches;
    }
}
