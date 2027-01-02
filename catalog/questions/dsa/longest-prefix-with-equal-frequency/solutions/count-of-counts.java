class Solution {
    public int longestEqualPrefix(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        Map<Integer, Integer> byCount = new HashMap<>();
        int top = 0;
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            int size = i + 1;
            int c = count.getOrDefault(nums[i], 0);
            if (c > 0) byCount.merge(c, -1, Integer::sum);
            count.put(nums[i], c + 1);
            byCount.merge(c + 1, 1, Integer::sum);
            top = Math.max(top, c + 1);
            int lone = byCount.getOrDefault(1, 0);
            int atTop = byCount.getOrDefault(top, 0);
            int under = top - 1;
            int below = byCount.getOrDefault(under, 0);
            long withLone = 1 + (long) atTop * top;      // one value once, the rest at the top count
            long withTop = top + (long) below * under;   // one value at the top count, the rest one below
            // drop: the count of the value that gives up a copy, 0 when none can
            int drop = 0;
            if (top == 1 || (lone == 1 && withLone == size)) drop = 1;
            else if (atTop == 1 && withTop == size) drop = top;
            if (drop > 0) best = size;
        }
        return best;
    }
}
