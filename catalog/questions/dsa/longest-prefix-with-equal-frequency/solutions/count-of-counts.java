class Solution {
    public int longestEqualPrefix(int[] nums) {
        Map<Integer, Long> count = new HashMap<>();
        Map<Long, Long> byCount = new HashMap<>();
        long top = 0;
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            long c = count.getOrDefault(nums[i], 0L);
            if (c > 0) byCount.merge(c, -1L, Long::sum);
            count.put(nums[i], c + 1);
            byCount.merge(c + 1, 1L, Long::sum);
            top = Math.max(top, c + 1);
            long n = i + 1;
            boolean good = top == 1
                || (byCount.getOrDefault(1L, 0L) == 1 && byCount.getOrDefault(top, 0L) * top == n - 1)
                || (byCount.getOrDefault(top, 0L) == 1 && byCount.getOrDefault(top - 1, 0L) * (top - 1) + top == n);
            if (good) best = (int) n;
        }
        return best;
    }
}
