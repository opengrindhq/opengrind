class Solution {
    public int subarraysWithKDistinct(int[] nums, int k) {
        int atMostK = atMost(nums, k);
        int fewer = atMost(nums, k - 1);
        return atMostK - fewer;
    }

    private int atMost(int[] nums, int limit) {
        if (limit == 0) return 0;
        int[] counts = new int[nums.length + 1];
        int distinct = 0, left = 0;
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            if (counts[value]++ == 0) distinct++;
            while (distinct > limit) {
                int out = nums[left];
                if (--counts[out] == 0) distinct--;
                left++;
            }
            int width = right - left + 1;  // every start from left to right fits
            total += width;
        }
        return (int) total;
    }
}
