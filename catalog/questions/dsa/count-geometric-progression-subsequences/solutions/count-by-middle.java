class Solution {
    public int countGp(int[] nums, int ratio) {
        final long MOD = 1000000007L;
        Map<Long, Long> left = new HashMap<>();
        Map<Long, Long> right = new HashMap<>();
        for (int x : nums) right.merge((long) x, 1L, Long::sum);
        long total = 0;
        for (int x : nums) {
            right.merge((long) x, -1L, Long::sum);
            if (x % ratio == 0) {
                long before = left.getOrDefault((long) (x / ratio), 0L);
                long after = right.getOrDefault((long) x * ratio, 0L);
                total = (total + before * after) % MOD;
            }
            left.merge((long) x, 1L, Long::sum);
        }
        return (int) total;
    }
}
