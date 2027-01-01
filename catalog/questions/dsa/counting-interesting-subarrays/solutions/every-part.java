class Solution {
    public long countInterestingSubarrays(int[] nums, int modulo, int k) {
        long answer = 0;
        for (int start = 0; start < nums.length; start++) {
            int marks = 0;  // marked positions in the part from start to end
            for (int end = start; end < nums.length; end++) {
                int mark = nums[end] % modulo == k ? 1 : 0;
                marks += mark;
                int remainder = marks % modulo;
                if (remainder == k) answer++;
            }
        }
        return answer;
    }
}
