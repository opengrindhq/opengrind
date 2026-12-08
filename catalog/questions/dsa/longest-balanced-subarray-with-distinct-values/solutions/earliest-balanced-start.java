class Solution {
    public int longestBalanced(int[][] nums) {
        Map<String, ArrayDeque<Integer>> starts = new HashMap<>();
        Map<Integer, Integer> last = new HashMap<>();
        starts.computeIfAbsent("0,0", k -> new ArrayDeque<>()).addLast(0);
        int[] counts = new int[3];
        int low = 0, best = 0;
        for (int r = 0; r < nums.length; r++) {
            int cat = nums[r][0], val = nums[r][1];
            if (last.containsKey(val)) low = Math.max(low, last.get(val) + 1);
            last.put(val, r);
            counts[cat]++;
            String key = (counts[1] - counts[0]) + "," + (counts[2] - counts[0]);
            ArrayDeque<Integer> q = starts.computeIfAbsent(key, k -> new ArrayDeque<>());
            while (!q.isEmpty() && q.peekFirst() < low) q.pollFirst();
            if (!q.isEmpty()) best = Math.max(best, r + 1 - q.peekFirst());
            q.addLast(r + 1);
        }
        return best;
    }
}
