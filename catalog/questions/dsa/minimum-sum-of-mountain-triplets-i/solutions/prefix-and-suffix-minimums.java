class Solution {
    public int minimumSum(int[] nums) {
        int n = nums.length;
        final int noValue = 1000000000;
        int[] before = new int[n];
        int[] after = new int[n];
        int smallest = noValue;
        for (int j = 0; j < n; j++) {
            before[j] = smallest;
            smallest = Math.min(smallest, nums[j]);
        }
        smallest = noValue;
        for (int j = n - 1; j >= 0; j--) {
            after[j] = smallest;
            smallest = Math.min(smallest, nums[j]);
        }
        int answer = -1;
        for (int j = 0; j < n; j++) {
            if (before[j] < nums[j] && after[j] < nums[j]) {
                int total = before[j] + nums[j] + after[j];
                if (answer == -1 || total < answer) answer = total;
            }
        }
        return answer;
    }
}
