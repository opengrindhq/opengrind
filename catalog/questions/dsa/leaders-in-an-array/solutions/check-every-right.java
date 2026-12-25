class Solution {
    public List<Integer> leaders(int[] nums) {
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            boolean isLeader = true;
            for (int j = i + 1; j < nums.length; j++) {
                if (nums[j] >= nums[i]) {
                    isLeader = false;
                    break;
                }
            }
            if (isLeader) {
                result.add(nums[i]);
            }
        }
        return result;
    }
}
