class Solution {
    public int countGp(int[] nums, int ratio) {
        final long MOD = 1000000007L;
        Map<Long, Long> left = new HashMap<>();
        Map<Long, Long> right = new HashMap<>();
        for (int x : nums) right.merge((long) x, 1L, Long::sum);
        long total = 0;
        for (int x : nums) {
            right.merge((long) x, -1L, Long::sum);
            long made = 0;
            int rest = x % ratio;
            if (rest == 0) {
                long first = x / ratio;
                long last = (long) x * ratio;
                long before = left.getOrDefault(first, 0L);
                long after = right.getOrDefault(last, 0L);
                made = before * after;
            }
            total = (total + made) % MOD;
            left.merge((long) x, 1L, Long::sum);
        }
        return (int) total;
    }
}
