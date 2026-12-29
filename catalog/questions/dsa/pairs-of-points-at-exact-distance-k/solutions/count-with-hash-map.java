class Solution {
    public int countPairs(int[][] coordinates, int k) {
        HashMap<Long, Integer> counts = new HashMap<>();
        long total = 0;
        for (int[] point : coordinates) {
            int x = point[0], y = point[1];
            for (int a = 0; a <= k; a++) {
                // The x part of the distance is a, so the y part is b. Only one spot is that far away.
                int b = k - a;
                int partnerX = x ^ a;
                int partnerY = y ^ b;
                int found = counts.getOrDefault(((long) partnerX << 20) | partnerY, 0);
                total += found;
            }
            // Every coordinate fits in 20 bits, so x and y pack into one key. Record the point after its lookups.
            counts.merge(((long) x << 20) | y, 1, Integer::sum);
        }
        return (int) total;
    }
}
