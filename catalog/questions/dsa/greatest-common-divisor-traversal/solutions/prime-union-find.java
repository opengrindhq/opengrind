class Solution {
    public boolean canTraverseAllPairs(int[] nums) {
        if (nums.length == 1) return true;
        int top = 0;
        for (int v : nums) {
            if (v == 1) return false;
            top = Math.max(top, v);
        }
        int[] smallest = new int[top + 1];
        for (int i = 0; i <= top; i++) smallest[i] = i;
        for (int p = 2; p * p <= top; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m <= top; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }

        int[] parent = new int[top + 1];
        for (int i = 0; i <= top; i++) parent[i] = i;
        for (int v : nums) {
            int x = v;
            while (x > 1) {
                int p = smallest[x];
                parent[rootOf(parent, v)] = rootOf(parent, p);
                while (x % p == 0) x /= p;
            }
        }

        int root = rootOf(parent, nums[0]);
        for (int v : nums) {
            if (rootOf(parent, v) != root) return false;
        }
        return true;
    }

    private int rootOf(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
