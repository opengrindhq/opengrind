class Solution {
    public int countCompleteDayPairs(int[] hours) {
        int[] seen = new int[24];
        int pairs = 0;
        for (int h : hours) {
            int leftover = h % 24;
            pairs += seen[(24 - leftover) % 24];
            seen[leftover]++;
        }
        return pairs;
    }
}
