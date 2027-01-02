class Solution {
    public int longestBalanced(int[][] nums) {
        Map<String, ArrayDeque<Integer>> starts = new HashMap<>();
        Map<Integer, Integer> last = new HashMap<>();
        starts.computeIfAbsent("0,0", k -> new ArrayDeque<>()).addLast(0);
        int[] counts = new int[3];
        int low = 0, best = 0;
        for (int r = 0; r < nums.length; r++) {
            int cat = nums[r][0], val = nums[r][1];
            if (last.containsKey(val)) {
                int earlier = last.get(val);
                low = Math.max(low, earlier + 1);
            }
            last.put(val, r);
            counts[cat]++;
            int end = r + 1;
            String gaps = (counts[1] - counts[0]) + "," + (counts[2] - counts[0]);
            ArrayDeque<Integer> same = starts.computeIfAbsent(gaps, k -> new ArrayDeque<>());
            while (!same.isEmpty() && same.peekFirst() < low) same.pollFirst();
            int length = 0;
            if (!same.isEmpty()) {
                int start = same.peekFirst();
                length = end - start;
                best = Math.max(best, length);
            }
            same.addLast(end);
        }
        return best;
    }
}
