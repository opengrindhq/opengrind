class Solution {
    public int subarraysDivByK(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            int total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];  // the sum of the piece from start to end
                int remainder = total % k;
                if (remainder == 0) count++;
            }
        }
        return count;
    }
}
