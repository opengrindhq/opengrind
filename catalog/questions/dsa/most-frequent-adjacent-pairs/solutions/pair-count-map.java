class Solution {
    public int[] mostFrequentAdjacentPair(int[] arr) {
        Map<Long, Integer> counts = new HashMap<>();
        long bestKey = 0;
        int best = 0;
        for (int i = 0; i + 1 < arr.length; i++) {
            long key = ((long) arr[i] << 32) | (arr[i + 1] & 0xFFFFFFFFL);
            int c = counts.merge(key, 1, Integer::sum);
            if (c > best) {
                best = c;
                bestKey = key;
            }
        }
        return new int[] {(int) (bestKey >> 32), (int) bestKey};
    }
}
