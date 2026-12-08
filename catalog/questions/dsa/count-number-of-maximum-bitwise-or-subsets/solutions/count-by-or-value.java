class Solution {
    public int countMaxOrSubsets(int[] nums) {
        Map<Integer, Integer> ways = new HashMap<>();
        for (int x : nums) {
            Map<Integer, Integer> grown = new HashMap<>(ways);
            for (Map.Entry<Integer, Integer> entry : ways.entrySet()) {
                grown.merge(entry.getKey() | x, entry.getValue(), Integer::sum);
            }
            grown.merge(x, 1, Integer::sum);
            ways = grown;
        }
        int best = 0;
        for (int value : ways.keySet()) {
            best = Math.max(best, value);
        }
        return ways.get(best);
    }
}
