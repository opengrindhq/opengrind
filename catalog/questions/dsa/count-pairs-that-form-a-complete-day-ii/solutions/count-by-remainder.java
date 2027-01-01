class Solution {
    public long countCompleteDayPairs(int[] hours) {
        long[] counts = new long[24];  // counts[r]: earlier tasks that are r hours past a whole day
        long pairs = 0;
        for (int length : hours) {
            int leftover = length % 24;
            int partner = (24 - leftover) % 24;  // the last % 24 turns 24 into 0
            long found = counts[partner];
            pairs += found;
            counts[leftover]++;  // after the lookup, so a task never pairs with itself
        }
        return pairs;
    }
}
