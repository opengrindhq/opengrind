class Solution {
    public int countPairs(int[][] coordinates, int k) {
        HashMap<Long, Integer> counts = new HashMap<>();
        long total = 0;
        for (int[] point : coordinates) {
            int x = point[0], y = point[1];
            for (int a = 0; a <= k; a++) {
                long key = ((long) (x ^ a) << 20) | (y ^ (k - a));
                total += counts.getOrDefault(key, 0);
            }
            counts.merge(((long) x << 20) | y, 1, Integer::sum);
        }
        return (int) total;
    }
}
