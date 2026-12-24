class Solution {
    public List<Integer> findDuplicates(int[] nums) {
        List<Integer> result = new ArrayList<>();
        for (int k = 0; k < nums.length; k++) {
            int x = Math.abs(nums[k]);
            int i = x - 1;
            if (nums[i] < 0) {
                result.add(x);
            } else {
                nums[i] = -nums[i];
            }
        }
        return result;
    }
}
