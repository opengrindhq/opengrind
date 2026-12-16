class Solution {
    public List<List<Integer>> threeSum(int[] nums) {
        Set<List<Integer>> found = new HashSet<>();
        int n = nums.length;
        for (int i = 0; i + 2 < n; i++) {
            for (int j = i + 1; j + 1 < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = nums[i] + nums[j] + nums[k];
                    if (total == 0) {
                        List<Integer> triple = Arrays.asList(nums[i], nums[j], nums[k]);
                        Collections.sort(triple);
                        found.add(triple); // sorted, so the same three values are kept once
                    }
                }
            }
        }
        return new ArrayList<>(found);
    }
}
