class Solution {
    public boolean splitArrayWithEqualSums(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int index = 0; index < n; index++) {
            prefix[index + 1] = prefix[index] + nums[index];
        }
        long total = prefix[n];
        for (int left = 1; left < n; left++) {
            for (int mid = left + 2; mid < n; mid++) {
                for (int right = mid + 2; right < n - 1; right++) {
                    long first = prefix[left];
                    long second = prefix[mid] - prefix[left + 1];
                    long third = prefix[right] - prefix[mid + 1];
                    long fourth = total - prefix[right + 1];
                    if (first == second && second == third && third == fourth) {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}
