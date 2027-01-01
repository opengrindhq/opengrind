class Solution {
    public int countGoodPartitions(int[] nums) {
        final long mod = 1000000007L;
        int n = nums.length;
        Set<Integer> left = new HashSet<>();
        long ways = 1;
        for (int i = 0; i < n - 1; i++) {  // the gap just after position i
            left.add(nums[i]);
            int twin = 0;  // a value found on both sides; 0 means none, since values start at 1
            for (int j = i + 1; j < n; j++) {
                if (left.contains(nums[j])) {
                    twin = nums[j];
                    break;
                }
            }
            if (twin == 0) ways = ways * 2 % mod;
        }
        return (int) ways;
    }
}
