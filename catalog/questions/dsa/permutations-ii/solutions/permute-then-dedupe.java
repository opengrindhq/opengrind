class Solution {
    public List<List<Integer>> permuteUnique(int[] nums) {
        Set<List<Integer>> seen = new HashSet<>();
        List<List<Integer>> result = new ArrayList<>();
        permutations(nums, new boolean[nums.length], new ArrayList<>(), seen, result);
        return result;
    }

    // Fills p with every ordering of the positions, so equal values still count as separate copies.
    private void permutations(int[] nums, boolean[] used, List<Integer> p, Set<List<Integer>> seen, List<List<Integer>> result) {
        if (p.size() == nums.length) {
            List<Integer> copy = new ArrayList<>(p);
            if (seen.add(copy)) {
                result.add(copy);
            }
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            p.add(nums[i]);
            permutations(nums, used, p, seen, result);
            p.remove(p.size() - 1);
            used[i] = false;
        }
    }
}
