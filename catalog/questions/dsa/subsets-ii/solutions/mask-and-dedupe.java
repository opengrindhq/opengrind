class Solution {
    public List<List<Integer>> subsetsWithDup(int[] nums) {
        int n = nums.length;
        Set<List<Integer>> seen = new HashSet<>();
        for (int mask = 0; mask < (1 << n); mask++) {
            // One bit for each position: 1 takes the value there, 0 leaves it.
            int[] bits = new int[n];
            for (int i = 0; i < n; i++) bits[i] = (mask >> i) & 1;
            List<Integer> subset = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (bits[i] == 1) subset.add(nums[i]);
            }
            // Sorted, so the same values picked from other positions give the same subset.
            Collections.sort(subset);
            seen.add(subset);
        }
        return new ArrayList<>(seen);
    }
}
