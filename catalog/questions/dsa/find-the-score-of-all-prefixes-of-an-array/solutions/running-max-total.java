class Solution {
    public long[] findPrefixScore(int[] nums) {
        long[] answer = new long[nums.length];
        long largest = 0;
        long total = 0;
        for (int i = 0; i < nums.length; i++) {
            largest = Math.max(largest, nums[i]);
            long converted = nums[i] + largest;
            total += converted;
            answer[i] = total;
        }
        return answer;
    }
}
