class Solution {
    public int[] maxSubsequence(int[] nums, int k) {
        Integer[] order = new Integer[nums.length];
        for (int i = 0; i < nums.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums[b], nums[a]));
        int[] keep = new int[k];
        for (int i = 0; i < k; i++) {
            keep[i] = order[i];
        }
        Arrays.sort(keep);
        int[] result = new int[k];
        for (int i = 0; i < k; i++) {
            result[i] = nums[keep[i]];
        }
        return result;
    }
}
