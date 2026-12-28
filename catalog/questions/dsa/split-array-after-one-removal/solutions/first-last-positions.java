class Solution {
    public boolean canSplitAfterRemoval(int[] nums) {
        int n = nums.length;
        long[] pre = new long[n + 1]; // pre[s]: the sum of the first s values
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        long total = pre[n];
        // A cut at s has s values of nums on its left.
        Map<Long, Integer> first = new HashMap<>(), last = new HashMap<>();
        for (int s = 1; s <= n - 2; s++) first.putIfAbsent(pre[s], s);
        for (int c = 2; c <= n - 1; c++) last.put(pre[c], c);
        for (int r = 0; r < n; r++) {
            long x = nums[r];
            long rest = total - x;
            boolean odd = rest % 2 != 0;
            if (odd) continue;
            long half = rest / 2;
            long withX = half + x; // the running total at a cut after x still counts x
            int late = last.getOrDefault(withX, 0); // 0: no such cut
            int early = first.getOrDefault(half, n); // n: no such cut
            if (late > r || early <= r) return true;
        }
        return false;
    }
}
