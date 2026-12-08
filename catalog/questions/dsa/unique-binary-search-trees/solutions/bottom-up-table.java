class Solution {
    public int numTrees(int n) {
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int size = 1; size <= n; size++) {
            for (int left = 0; left < size; left++) {
                ways[size] += ways[left] * ways[size - 1 - left];
            }
        }
        return (int) ways[n];
    }
}
