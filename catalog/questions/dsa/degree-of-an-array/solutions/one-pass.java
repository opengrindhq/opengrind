class Solution {
    public int findShortestSubArray(int[] nums) {
        Map<Integer, Integer> first = new HashMap<>();
        Map<Integer, Integer> last = new HashMap<>();
        Map<Integer, Integer> count = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            first.putIfAbsent(x, i);
            last.put(x, i);
            count.merge(x, 1, Integer::sum);
        }
        int top = 0;
        for (int c : count.values()) top = Math.max(top, c);
        int best = nums.length;
        for (int x : count.keySet()) {
            if (count.get(x) == top) best = Math.min(best, last.get(x) - first.get(x) + 1);
        }
        return best;
    }
}
