class Solution {
    public int countSubarrays(int[] nums) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            int end = start + 4;
            if (end < nums.length) {
                count++;
            }
        }
        return count;
    }
}
