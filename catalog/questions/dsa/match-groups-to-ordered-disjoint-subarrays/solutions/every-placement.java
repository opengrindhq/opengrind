class Solution {
    private boolean fits(int[] nums, List<Integer> wanted, int start) {
        for (int t = 0; t < wanted.size(); t++) {
            if (nums[start + t] != wanted.get(t)) return false;
        }
        return true;
    }

    // Can group g and every group after it be placed from index pos on?
    private boolean place(List<List<Integer>> groups, int[] nums, int g, int pos) {
        if (g == groups.size()) return true;
        List<Integer> group = groups.get(g);
        for (int start = pos; start + group.size() <= nums.length; start++) {
            if (fits(nums, group, start)) {
                int after = start + group.size();  // where the next group may begin
                if (place(groups, nums, g + 1, after)) return true;
            }
        }
        return false;
    }

    public boolean canChoose(List<List<Integer>> groups, int[] nums) {
        return place(groups, nums, 0, 0);
    }
}
