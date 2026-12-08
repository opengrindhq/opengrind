class Solution {
    public int[] arrayChange(int[] nums, int[][] operations) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            position.put(nums[i], i);
        }
        for (int[] op : operations) {
            int i = position.remove(op[0]);
            nums[i] = op[1];
            position.put(op[1], i);
        }
        return nums;
    }
}
