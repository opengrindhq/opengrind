class Solution {
    public int minimumSum(int[] nums) {
        int n = nums.length;
        final int noValue = 1000000000;
        int[] before = new int[n];
        int[] after = new int[n];
        int smallest = noValue;
        for (int i = 0; i < n; i++) {
            before[i] = smallest;
            smallest = Math.min(smallest, nums[i]);
        }
        smallest = noValue;
        for (int j = n - 1; j >= 0; j--) {
            after[j] = smallest;
            smallest = Math.min(smallest, nums[j]);
        }
        int answer = -1;
        for (int middle = 0; middle < n; middle++) {
            if (before[middle] < nums[middle] && after[middle] < nums[middle]) {
                int total = before[middle] + nums[middle] + after[middle];
                if (answer == -1 || total < answer) answer = total;
            }
        }
        return answer;
    }
}
