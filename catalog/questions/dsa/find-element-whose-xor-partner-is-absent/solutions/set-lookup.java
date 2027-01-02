class Solution {
    public int findUnpaired(int[] nums, int k) {
        Set<Integer> present = new HashSet<>();
        for (int x : nums) present.add(x);
        for (int i = 0; i < nums.length; i++) {
            int partner = nums[i] ^ k;
            if (!present.contains(partner)) return nums[i];
        }
        return -1;
    }
}
