class Solution {
    public int minimumSeconds(int[] nums) {
        int n = nums.length;
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < n; i++) {
            positions.computeIfAbsent(nums[i], key -> new ArrayList<>()).add(i);
        }
        int best = Integer.MAX_VALUE;
        for (Map.Entry<Integer, List<Integer>> entry : positions.entrySet()) {
            int value = entry.getKey();
            List<Integer> where = entry.getValue();
            // The stretch across the join: from the last copy round to the first, whose slot counts as n further on.
            int left = where.get(where.size() - 1);
            int right = where.get(0) + n;
            int gap = right - left;
            int widest = gap;
            // The stretches between neighbouring copies.
            for (int k = 1; k < where.size(); k++) {
                left = where.get(k - 1);
                right = where.get(k);
                gap = right - left;
                widest = Math.max(widest, gap);
            }
            // The widest stretch fills from both ends, so its slowest slot waits half the steps, rounded down.
            int seconds = widest / 2;
            best = Math.min(best, seconds);
        }
        return best;
    }
}
