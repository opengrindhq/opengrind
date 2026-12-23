class Solution {
    public int findShortestSubArray(int[] nums) {
        Map<Integer, Integer> first = new HashMap<>();
        Map<Integer, Integer> last = new HashMap<>();
        Map<Integer, Integer> count = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            first.putIfAbsent(x, i);
            last.put(x, i);
            int copies = count.getOrDefault(x, 0) + 1;
            count.put(x, copies);
        }
        int top = 0;
        for (int copies : count.values()) top = Math.max(top, copies);
        int best = nums.length;
        for (int value : count.keySet()) {
            int copies = count.get(value);
            int start = first.get(value);
            int end = last.get(value);
            int length = end - start + 1;
            if (copies == top) best = Math.min(best, length);
        }
        return best;
    }
}
