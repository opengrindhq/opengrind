class Solution {
    public int findLongestChain(int[][] pairs) {
        int[][] ordered = pairs.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[1], y[1]));
        int chain = 0;
        int lastEnd = Integer.MIN_VALUE;  // nothing is taken yet, so nothing is in the way
        for (int[] p : ordered) {
            int left = p[0], right = p[1];
            // Every taken pair ends by lastEnd, so one comparison is enough.
            if (left > lastEnd) {
                chain++;
                lastEnd = right;
            }
        }
        return chain;
    }
}
