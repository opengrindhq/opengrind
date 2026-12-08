class Solution {
    public long countBadPairs(int[] nums) {
        Map<Long, Integer> seen = new HashMap<>();  // how many earlier positions had each value of nums[i] - i
        long good = 0;
        for (int i = 0; i < nums.length; i++) {
            long key = (long) nums[i] - i;
            int before = seen.getOrDefault(key, 0);
            good += before;
            seen.put(key, before + 1);
        }
        long n = nums.length;
        return n * (n - 1) / 2 - good;
    }
}
