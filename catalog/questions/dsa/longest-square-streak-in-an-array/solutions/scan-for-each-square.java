class Solution {
    public int longestSquareStreak(int[] nums) {
        final long limit = 100000; // no value in the list is larger
        int best = -1;
        for (int start : nums) {
            long value = start;
            int length = 1;
            while (value * value <= limit) {
                long square = value * value;
                // Each square is looked for by scanning the list from the front.
                boolean found = scan(nums, square);
                if (!found) break;
                value = square;
                length++;
            }
            if (length >= 2) best = Math.max(best, length);
        }
        return best;
    }

    private boolean scan(int[] nums, long square) {
        for (int v : nums) {
            if (v == square) return true;
        }
        return false;
    }
}
