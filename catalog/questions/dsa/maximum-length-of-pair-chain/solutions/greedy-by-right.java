class Solution {
    public int findLongestChain(int[][] pairs) {
        int[][] sorted = pairs.clone();
        Arrays.sort(sorted, (x, y) -> Integer.compare(x[1], y[1]));
        int chain = 0;
        int lastEnd = Integer.MIN_VALUE;
        for (int[] p : sorted) {
            if (p[0] > lastEnd) {
                chain++;
                lastEnd = p[1];
            }
        }
        return chain;
    }
}
