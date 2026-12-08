class Solution {
    public int longestSquareStreak(int[] nums) {
        Set<Long> present = new HashSet<>();
        for (int v : nums) present.add((long) v);
        int best = -1;
        for (long start : present) {
            long value = start;
            int length = 1;
            while (value * value <= 100000L && present.contains(value * value)) {
                value *= value;
                length++;
            }
            if (length >= 2) best = Math.max(best, length);
        }
        return best;
    }
}
