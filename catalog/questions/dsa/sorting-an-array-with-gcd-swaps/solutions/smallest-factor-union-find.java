class Solution {
    public boolean canSortWithGcdSwaps(int[] nums) {
        int limit = 1;
        for (int v : nums) {
            limit = Math.max(limit, v + 1);
        }
        // Smallest prime factor of every number up to the largest value.
        int[] spf = new int[limit];
        for (int i = 0; i < limit; i++) {
            spf[i] = i;
        }
        for (int i = 2; (long) i * i < limit; i++) {
            if (spf[i] == i) {
                for (int j = i * i; j < limit; j += i) {
                    if (spf[j] == j) spf[j] = i;
                }
            }
        }
        int[] parent = new int[limit];
        for (int i = 0; i < limit; i++) {
            parent[i] = i;
        }
        // Join each value's prime factors into one set. Values that share a factor then share a set.
        for (int v : nums) {
            int first = spf[v];
            int x = v;
            while (x > 1) {
                int p = spf[x];
                int rootP = find(parent, p), rootFirst = find(parent, first);
                parent[rootP] = rootFirst;
                while (x % p == 0) x /= p;
            }
        }
        // Each position can be filled only by a value from its own set.
        int[] order = nums.clone();
        Arrays.sort(order);
        for (int i = 0; i < nums.length; i++) {
            int original = nums[i], target = order[i];
            int groupNow = find(parent, spf[original]), groupGoal = find(parent, spf[target]);
            if (original != target && groupNow != groupGoal) return false;
        }
        return true;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
