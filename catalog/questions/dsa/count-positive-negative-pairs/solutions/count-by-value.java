class Solution {
    public long countPairs(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int v : arr) counts.merge(v, 1, Integer::sum);
        long total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int v = entry.getKey();
            if (v > 0) total += (long) entry.getValue() * counts.getOrDefault(-v, 0);
        }
        return total;
    }
}
