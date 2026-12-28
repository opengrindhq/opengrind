class Solution {
    public boolean canSortWithGcdSwaps(int[] nums) {
        int n = nums.length;
        // Every position starts in a group of its own, named by its index.
        int[] group = new int[n];
        for (int i = 0; i < n; i++) {
            group[i] = i;
        }
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int shared = gcd(nums[i], nums[j]);
                if (shared > 1 && group[i] != group[j]) {
                    int old = group[j], now = group[i];
                    for (int k = 0; k < n; k++) {
                        if (group[k] == old) group[k] = now;
                    }
                }
            }
        }
        // order[i] is where the value that belongs at position i stands now.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        for (int pos = 0; pos < n; pos++) {
            if (group[pos] != group[order[pos]]) return false;
        }
        return true;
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
