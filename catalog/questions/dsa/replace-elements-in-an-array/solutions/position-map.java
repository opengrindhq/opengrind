class Solution {
    public int[] arrayChange(int[] nums, int[][] operations) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            position.put(nums[i], i);
        }
        for (int[] op : operations) {
            int oldValue = op[0], newValue = op[1];
            int i = position.remove(oldValue);
            nums[i] = newValue;
            position.put(newValue, i);
        }
        return nums;
    }
}
