class Solution {
    public int sumOfUnique(int[] nums) {
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            boolean repeated = false;
            for (int j = 0; j < nums.length; j++) {
                if (j != i && nums[j] == value) {
                    repeated = true; // one other copy is enough
                    break;
                }
            }
            if (!repeated) {
                total += value;
            }
        }
        return total;
    }
}
