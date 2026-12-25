class Solution {
    public List<List<Integer>> findSubsequences(int[] nums) {
        int n = nums.length;
        Set<List<Integer>> found = new HashSet<>();
        for (int mask = 0; mask < (1 << n); mask++) {
            // One bit for each position: 1 takes the entry there, 0 leaves it.
            int[] bits = new int[n];
            for (int i = 0; i < n; i++) bits[i] = mask >> i & 1;
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (bits[i] == 1) picked.add(nums[i]);
            }
            if (picked.size() >= 2 && neverDrops(picked)) {
                found.add(picked);
            }
        }
        return new ArrayList<>(found);
    }

    private boolean neverDrops(List<Integer> picked) {
        for (int i = 1; i < picked.size(); i++) {
            if (picked.get(i) < picked.get(i - 1)) return false;
        }
        return true;
    }
}
