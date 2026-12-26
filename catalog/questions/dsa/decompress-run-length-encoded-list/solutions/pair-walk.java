class Solution {
    public int[] decompressRleList(int[] nums) {
        int total = 0;
        for (int i = 0; i < nums.length; i += 2) total += nums[i];
        int[] result = new int[total];
        int pos = 0;
        for (int i = 0; i < nums.length; i += 2) {
            int count = nums[i], value = nums[i + 1];
            for (int k = 0; k < count; k++) result[pos++] = value;
        }
        return result;
    }
}
