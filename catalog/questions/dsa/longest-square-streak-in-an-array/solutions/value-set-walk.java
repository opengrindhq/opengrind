class Solution {
    public int longestSquareStreak(int[] nums) {
        final long limit = 100000; // no value in the list is larger
        Set<Long> present = new HashSet<>();
        for (int v : nums) present.add((long) v);
        int best = -1;
        for (long start : present) {
            long value = start;
            int length = 1;
            long square = value * value;
            while (square <= limit && present.contains(square)) {
                value = square;
                length++;
                square = value * value;
            }
            if (length >= 2) best = Math.max(best, length);
        }
        return best;
    }
}
