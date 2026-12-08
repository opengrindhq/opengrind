class Solution {
    public List<Integer> findDuplicates(int[] nums) {
        List<Integer> result = new ArrayList<>();
        for (int k = 0; k < nums.length; k++) {
            int i = Math.abs(nums[k]) - 1;
            if (nums[i] < 0) {
                result.add(i + 1);
            } else {
                nums[i] = -nums[i];
            }
        }
        return result;
    }
}
