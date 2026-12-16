class Solution {
    public int[] twoSum(int[] nums, int target) {
        HashMap<Integer, Integer> seen = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            int need = target - value; // the only value that finishes a pair with this one
            Integer j = seen.get(need);
            if (j != null) {
                return new int[] {j, i};
            }
            seen.put(value, i);
        }
        return new int[] {};
    }
}
