class Solution {
    public int countCompleteDayPairs(int[] hours) {
        int[] seen = new int[24];
        int pairs = 0;
        for (int h : hours) {
            int leftover = h % 24;
            int partner = (24 - leftover) % 24;  // the last % 24 turns 24 into 0
            int found = seen[partner];
            pairs += found;
            seen[leftover]++;  // after the lookup, so an entry never pairs with itself
        }
        return pairs;
    }
}
