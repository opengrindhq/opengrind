class Solution {
    public boolean canChoose(List<List<Integer>> groups, int[] nums) {
        int pos = 0;
        for (List<Integer> group : groups) {
            int start = -1;
            for (int s = pos; s + group.size() <= nums.length && start < 0; s++) {
                boolean match = true;
                for (int t = 0; t < group.size() && match; t++) {
                    if (nums[s + t] != group.get(t)) match = false;
                }
                if (match) start = s;
            }
            if (start < 0) return false;
            pos = start + group.size();
        }
        return true;
    }
}
