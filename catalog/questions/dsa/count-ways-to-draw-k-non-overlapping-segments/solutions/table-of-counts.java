class Solution {
    public int countSegmentSets(int n, int k) {
        final int MOD = 1000000007;
        // ways[drawn][last] = sets of `drawn` segments that use only points 0 to last.
        int[][] ways = new int[k + 1][n];
        for (int point = 0; point < n; point++) ways[0][point] = 1; // drawing nothing is one way
        for (int drawn = 1; drawn <= k; drawn++) {
            long ending = 0; // sets whose final segment ends exactly at last
            for (int last = 1; last < n; last++) {
                ending = (ending + ways[drawn - 1][last - 1]) % MOD;
                long unused = ways[drawn][last - 1]; // sets where nothing ends at last
                ways[drawn][last] = (int) ((unused + ending) % MOD);
            }
        }
        return ways[k][n - 1];
    }
}
