class Solution {
    public int longestEqualSubarray(int[] nums, int k) {
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            positions.computeIfAbsent(nums[i], value -> new ArrayList<>()).add(i);
        }
        int best = 0;
        for (List<Integer> spots : positions.values()) {
            int left = 0;
            for (int right = 0; right < spots.size(); right++) {
                int kept = right - left + 1;
                int deleted = spots.get(right) - spots.get(left) + 1 - kept;  // the other values in the stretch
                while (deleted > k) {
                    left++;
                    kept = right - left + 1;
                    deleted = spots.get(right) - spots.get(left) + 1 - kept;
                }
                best = Math.max(best, kept);
            }
        }
        return best;
    }
}
