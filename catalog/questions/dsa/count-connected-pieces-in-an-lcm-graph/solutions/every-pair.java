class Solution {
    private int[] parent;

    private long gcd(long a, long b) {
        while (b != 0) {
            long rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int countComponents(int[] nums, int threshold) {
        int n = nums.length;
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Divide first, and use 64 bits: this can reach 10^18.
                long common = nums[i] / gcd(nums[i], nums[j]) * nums[j];
                if (common <= threshold) {
                    int rootI = find(i), rootJ = find(j);
                    if (rootI != rootJ) parent[rootI] = rootJ;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (find(i) == i) groups++;
        return groups;
    }
}
