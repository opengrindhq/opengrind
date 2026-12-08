class Solution {
    public int subarraysWithKDistinct(int[] nums, int k) {
        return atMost(nums, k) - atMost(nums, k - 1);
    }

    private int atMost(int[] nums, int limit) {
        if (limit == 0) return 0;
        int[] counts = new int[nums.length + 1];
        int distinct = 0, left = 0;
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            if (counts[nums[right]]++ == 0) distinct++;
            while (distinct > limit) {
                if (--counts[nums[left]] == 0) distinct--;
                left++;
            }
            total += right - left + 1;
        }
        return (int) total;
    }
}
