class Solution {
    public List<List<Integer>> findSubsequences(int[] nums) {
        List<List<Integer>> found = new ArrayList<>();
        extend(nums, 0, new ArrayList<>(), found);
        return found;
    }

    private void extend(int[] nums, int start, List<Integer> path, List<List<Integer>> found) {
        if (path.size() >= 2) {
            found.add(new ArrayList<>(path));
        }
        Set<Integer> tried = new HashSet<>();
        for (int i = start; i < nums.length; i++) {
            int value = nums[i];
            if (!path.isEmpty() && value < path.get(path.size() - 1)) continue;
            if (!tried.add(value)) continue;
            path.add(value);
            extend(nums, i + 1, path, found);
            path.remove(path.size() - 1);
        }
    }
}
