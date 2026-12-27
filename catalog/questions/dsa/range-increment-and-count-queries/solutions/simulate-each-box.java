class Solution {
    public int[] countAtLeast(int n, int[][] ranges, int[] queries) {
        int[] coins = new int[n];
        for (int[] r : ranges) {
            int left = r[0], right = r[1];
            for (int box = left; box <= right; box++) {
                coins[box]++;
            }
        }
        int[] out = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int x = queries[q];
            int count = 0;
            for (int held : coins) {
                if (held >= x) {
                    count++;
                }
            }
            out[q] = count;
        }
        return out;
    }
}
