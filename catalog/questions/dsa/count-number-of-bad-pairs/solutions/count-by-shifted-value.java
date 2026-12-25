class Solution {
    public long countBadPairs(int[] nums) {
        long n = nums.length;
        long total = n * (n - 1) / 2;
        Map<Integer, Integer> seen = new HashMap<>();  // how many earlier positions had each key
        long good = 0;
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            int key = value - i;
            int before = seen.getOrDefault(key, 0);
            good += before;
            seen.put(key, before + 1);
        }
        return total - good;
    }
}
