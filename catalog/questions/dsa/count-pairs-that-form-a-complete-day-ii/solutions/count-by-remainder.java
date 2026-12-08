class Solution {
    public long countCompleteDayPairs(int[] hours) {
        long[] count = new long[24];  // how many earlier hours had each remainder when divided by 24
        long pairs = 0;
        for (int h : hours) {
            int r = h % 24;
            pairs += count[(24 - r) % 24];
            count[r]++;
        }
        return pairs;
    }
}
