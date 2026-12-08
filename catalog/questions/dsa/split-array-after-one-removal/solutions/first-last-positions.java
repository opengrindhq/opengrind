class Solution {
    public boolean canSplitAfterRemoval(int[] nums) {
        int n = nums.length;
        long[] pre = new long[n + 1];
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        long total = pre[n];
        Map<Long, Integer> first = new HashMap<>(), last = new HashMap<>();
        for (int s = 1; s <= n - 2; s++) first.putIfAbsent(pre[s], s);
        for (int s = 2; s <= n - 1; s++) last.put(pre[s], s);
        for (int r = 0; r < n; r++) {
            long x = nums[r];
            if ((total + x) % 2 == 0) {
                Integer s = last.get((total + x) / 2);
                if (s != null && s > r) return true;
            }
            if ((total - x) % 2 == 0) {
                Integer s = first.get((total - x) / 2);
                if (s != null && s <= r) return true;
            }
        }
        return false;
    }
}
