class Solution {
    public long countPairs(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int v : arr) counts.merge(v, 1, Integer::sum);
        long total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            long times = entry.getValue();
            if (value > 0) {
                long negatives = counts.getOrDefault(-value, 0);
                long pairs = times * negatives;
                total += pairs;
            }
        }
        return total;
    }
}
