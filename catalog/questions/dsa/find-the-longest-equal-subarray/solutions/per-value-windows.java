class Solution {
    public int longestEqualSubarray(int[] nums, int k) {
        Map<Integer, List<Integer>> spots = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            spots.computeIfAbsent(nums[i], key -> new ArrayList<>()).add(i);
        }
        int best = 0;
        for (List<Integer> at : spots.values()) {
            int left = 0;
            for (int right = 0; right < at.size(); right++) {
                // The other values between the window's ends are the deletions it needs.
                while ((at.get(right) - at.get(left) + 1) - (right - left + 1) > k) {
                    left++;
                }
                best = Math.max(best, right - left + 1);
            }
        }
        return best;
    }
}
