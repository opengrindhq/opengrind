class Solution {
    public int mostCommonFrequency(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) counts.merge(x, 1, Integer::sum);
        TreeMap<Integer, Integer> byCount = new TreeMap<>();
        for (int c : counts.values()) byCount.merge(c, 1, Integer::sum);
        int bestF = 0, bestC = 0;
        for (Map.Entry<Integer, Integer> e : byCount.entrySet()) {
            if (e.getValue() > bestC) {
                bestF = e.getKey();
                bestC = e.getValue();
            }
        }
        return bestF;
    }
}
