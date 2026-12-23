class Solution {
    public int numOfWays(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        // Pascal's triangle of binomial coefficients modulo MOD.
        long[][] C = new long[n + 1][n + 1];
        for (int i = 0; i <= n; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        // Values are 1..n, so index children by value; 0 means no child.
        int[] left = new int[n + 1];
        int[] right = new int[n + 1];
        int root = nums[0];
        for (int idx = 1; idx < n; idx++) {
            int v = nums[idx];
            int cur = root;
            while (true) {
                if (v < cur) {
                    if (left[cur] != 0) cur = left[cur];
                    else { left[cur] = v; break; }
                } else {
                    if (right[cur] != 0) cur = right[cur];
                    else { right[cur] = v; break; }
                }
            }
        }
        int[] size = new int[n + 1];
        long ways = 1;
        for (int idx = n - 1; idx >= 0; idx--) {
            int node = nums[idx];
            int a = left[node] != 0 ? size[left[node]] : 0;
            int b = right[node] != 0 ? size[right[node]] : 0;
            size[node] = a + b + 1;
            long mixes = C[a + b][a]; // choose which a of the a + b places the left values take
            ways = ways * mixes % MOD;
        }
        return (int) ((ways - 1 + MOD) % MOD);
    }
}
