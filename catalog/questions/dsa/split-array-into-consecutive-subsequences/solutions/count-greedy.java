class Solution {
    public boolean isPossible(int[] nums) {
        Map<Integer, Integer> unused = new HashMap<>();
        Map<Integer, Integer> runsEnding = new HashMap<>();
        for (int x : nums) unused.merge(x, 1, Integer::sum);
        for (int x : nums) {
            if (unused.getOrDefault(x, 0) == 0) continue;  // already placed inside a run that started earlier
            unused.put(x, unused.get(x) - 1);
            if (runsEnding.getOrDefault(x - 1, 0) > 0) {
                runsEnding.put(x - 1, runsEnding.get(x - 1) - 1);
                runsEnding.merge(x, 1, Integer::sum);
            } else if (unused.getOrDefault(x + 1, 0) > 0 && unused.getOrDefault(x + 2, 0) > 0) {
                unused.put(x + 1, unused.get(x + 1) - 1);
                unused.put(x + 2, unused.get(x + 2) - 1);
                runsEnding.merge(x + 2, 1, Integer::sum);
            } else {
                return false;
            }
        }
        return true;
    }
}
