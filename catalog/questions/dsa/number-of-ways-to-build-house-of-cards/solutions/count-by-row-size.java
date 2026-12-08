class Solution {
    public long countHouses(int n) {
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int t = 1; 3 * t - 1 <= n; t++) {
            int cost = 3 * t - 1;
            for (int s = n; s >= cost; s--) ways[s] += ways[s - cost];
        }
        return ways[n];
    }
}
