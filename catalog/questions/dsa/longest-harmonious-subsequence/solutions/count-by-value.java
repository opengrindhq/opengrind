class Solution {
    public int findLHS(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        int best = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            Integer next = counts.get(entry.getKey() + 1);
            if (next != null) {
                best = Math.max(best, entry.getValue() + next);
            }
        }
        return best;
    }
}
