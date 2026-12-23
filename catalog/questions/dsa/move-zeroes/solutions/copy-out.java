class Solution {
    public void moveZeroes(int[] nums) {
        List<Integer> values = new ArrayList<>();
        for (int read = 0; read < nums.length; read++) {
            if (nums[read] != 0) values.add(nums[read]);
        }
        while (values.size() < nums.length) values.add(0);
        for (int i = 0; i < nums.length; i++) nums[i] = values.get(i);
    }
}
