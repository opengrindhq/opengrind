class Solution {
    public int mostCommonFrequency(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) counts.merge(x, 1, Integer::sum);
        TreeMap<Integer, Integer> byCount = new TreeMap<>();
        for (int c : counts.values()) byCount.merge(c, 1, Integer::sum);
        int bestF = 0, bestC = 0;
        for (Map.Entry<Integer, Integer> e : byCount.entrySet()) {
            int tally = e.getValue();  // how many values have this count
            if (tally > bestC) {
                bestF = e.getKey();
                bestC = tally;
            }
        }
        return bestF;
    }
}
