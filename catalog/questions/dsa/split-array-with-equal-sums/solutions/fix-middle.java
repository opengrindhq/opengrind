class Solution {
    public boolean splitArrayWithEqualSums(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int index = 0; index < n; index++) {
            prefix[index + 1] = prefix[index] + nums[index];
        }
        long total = prefix[n];
        for (int mid = 3; mid < n - 3; mid++) {
            Set<Long> leftSums = new HashSet<>();
            for (int left = 1; left < mid - 1; left++) {
                if (prefix[left] == prefix[mid] - prefix[left + 1]) {
                    leftSums.add(prefix[left]);
                }
            }
            if (leftSums.isEmpty()) {
                continue;
            }
            for (int right = mid + 2; right < n - 1; right++) {
                long third = prefix[right] - prefix[mid + 1];
                long fourth = total - prefix[right + 1];
                if (third == fourth && leftSums.contains(third)) {
                    return true;
                }
            }
        }
        return false;
    }
}
