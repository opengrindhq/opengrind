class Solution {
    public int[] smallestSubarrays(int[] nums) {
        int n = nums.length;
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int total = 0;  // the OR of everything from i to the end: the largest a run from i can reach
            for (int k = i; k < n; k++) total |= nums[k];
            int running = 0;
            for (int j = i; j < n; j++) {
                running |= nums[j];
                if (running == total) {
                    int length = j - i + 1;
                    answer[i] = length;
                    break;
                }
            }
        }
        return answer;
    }
}
