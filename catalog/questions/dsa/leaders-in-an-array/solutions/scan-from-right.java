class Solution {
    public List<Integer> leaders(int[] nums) {
        List<Integer> result = new ArrayList<>();
        boolean passedAny = false;
        int maxRight = 0;
        for (int i = nums.length - 1; i >= 0; i--) {
            if (!passedAny || nums[i] > maxRight) {
                result.add(nums[i]);
                maxRight = nums[i];
                passedAny = true;
            }
        }
        Collections.reverse(result);
        return result;
    }
}
