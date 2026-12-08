class Solution {
    public List<Integer> leaders(int[] nums) {
        List<Integer> result = new ArrayList<>();
        boolean any = false;
        int best = 0;
        for (int i = nums.length - 1; i >= 0; i--) {
            if (!any || nums[i] > best) {
                result.add(nums[i]);
                best = nums[i];
                any = true;
            }
        }
        Collections.reverse(result);
        return result;
    }
}
