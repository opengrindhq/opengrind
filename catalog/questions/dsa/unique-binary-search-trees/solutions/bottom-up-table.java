class Solution {
    public int numTrees(int n) {
        long[] ways = new long[n + 1];
        ways[0] = 1;  // an empty side has one shape
        for (int size = 1; size <= n; size++) {
            for (int root = 1; root <= size; root++) {
                int left = root - 1;      // values smaller than the root
                int right = size - root;  // values larger than the root
                long trees = ways[left] * ways[right];
                ways[size] += trees;
            }
        }
        return (int) ways[n];
    }
}
