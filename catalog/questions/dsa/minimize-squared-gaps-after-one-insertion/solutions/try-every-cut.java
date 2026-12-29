class Solution {
    public long minimizeSquaredGapsAfterOneInsertion(int[] nums) {
        long total = 0, most = 0;
        for (int i = 1; i < nums.length; i++) {
            int left = nums[i - 1], right = nums[i];
            int gap = Math.abs(right - left);
            long square = (long) gap * gap;
            total += square;
            // A number put inside this gap cuts it into two pieces: try every size of the first one.
            long[] cuts = new long[gap + 1];
            long cheapest = square;
            for (int piece = 0; piece <= gap; piece++) {
                cuts[piece] = (long) piece * piece + (long) (gap - piece) * (gap - piece);
                cheapest = Math.min(cheapest, cuts[piece]);
            }
            long saved = square - cheapest;
            most = Math.max(most, saved);
        }
        return total - most;
    }
}
