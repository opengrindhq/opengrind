class Solution {
    public int[] decompressRleList(int[] nums) {
        int total = 0;
        for (int i = 0; i < nums.length; i += 2) total += nums[i];
        int[] result = new int[total];
        int pos = 0;
        for (int i = 0; i < nums.length; i += 2) {
            for (int k = 0; k < nums[i]; k++) result[pos++] = nums[i + 1];
        }
        return result;
    }
}
