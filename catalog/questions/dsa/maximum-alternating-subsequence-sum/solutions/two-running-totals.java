class Solution {
    public long maxAlternatingSum(int[] nums) {
        long even = 0;                    // best score with an even number of picks; the next pick is added
        long odd = Long.MIN_VALUE / 4;    // best score with an odd number of picks; the next pick is taken away
        for (int x : nums) {
            // Work out both picks from the scores before x, then update.
            long added = even + x;
            long subtracted = odd - x;
            even = Math.max(even, subtracted);
            odd = Math.max(odd, added);
        }
        return Math.max(even, odd);
    }
}
