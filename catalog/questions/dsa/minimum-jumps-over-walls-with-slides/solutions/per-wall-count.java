class Solution {
    public long minJumps(int[] heights, int climb, int slide) {
        long net = climb - slide;
        long total = 0;
        for (int h : heights) {
            if (h <= climb) {
                total += 1;
            } else {
                total += 1 + (h - climb + net - 1) / net;
            }
        }
        return total;
    }
}
