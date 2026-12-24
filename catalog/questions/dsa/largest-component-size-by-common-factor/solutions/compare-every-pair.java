class Solution {
    public int largestComponentSize(int[] nums) {
        int n = nums.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;

        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int shared = gcd(nums[i], nums[j]);
                if (shared > 1) {
                    int rootI = find(parent, i), rootJ = find(parent, j);
                    parent[rootI] = rootJ;
                }
            }
        }

        int[] sizes = new int[n];
        int best = 0;
        for (int i = 0; i < n; i++) {
            int root = find(parent, i);
            sizes[root]++;
            best = Math.max(best, sizes[root]);
        }
        return best;
    }

    private int find(int[] parent, int i) {
        while (parent[i] != i) i = parent[i];
        return i;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
}
