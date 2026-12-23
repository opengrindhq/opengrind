class Solution {
    public int numSubarraysWithSum(int[] nums, int goal) {
        int answer = 0;
        for (int start = 0; start < nums.length; start++) {
            int total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];  // the sum of the stretch from start to end
                if (total == goal) answer++;
            }
        }
        return answer;
    }
}
