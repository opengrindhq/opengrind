class Solution {
    public int[] rearrangeArray(int[] nums) {
        int[] result = nums.clone();
        Arrays.sort(result);
        for (int i = 1; i + 1 < result.length; i += 2) {
            int temp = result[i];
            result[i] = result[i + 1];
            result[i + 1] = temp;
        }
        return result;
    }
}
