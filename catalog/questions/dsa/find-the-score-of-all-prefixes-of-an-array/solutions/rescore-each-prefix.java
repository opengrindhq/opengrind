class Solution {
    public long[] findPrefixScore(int[] nums) {
        long[] answer = new long[nums.length];
        for (int end = 0; end < nums.length; end++) {
            long largest = 0;
            long[] converted = new long[end + 1]; // the conversion array of this prefix, built from the start
            for (int i = 0; i <= end; i++) {
                largest = Math.max(largest, nums[i]);
                converted[i] = nums[i] + largest;
            }
            long total = 0;
            for (long value : converted) total += value;
            answer[end] = total;
        }
        return answer;
    }
}
