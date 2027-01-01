class Solution {
    public long countGood(int[] nums, int k) {
        HashMap<Integer, Long> counts = new HashMap<>(); // how often each value appears in the window nums[left..right]
        long pairs = 0; // equal pairs inside the window
        long total = 0;
        int left = 0;
        for (int right = 0; right < nums.length; right++) {
            int value = nums[right];
            long copies = counts.getOrDefault(value, 0L);
            pairs += copies; // the new value pairs with each copy already inside
            counts.put(value, copies + 1);
            long rest = pairs - (counts.get(nums[left]) - 1); // the pairs that stay if the leftmost number goes
            while (rest >= k) {
                pairs = rest;
                counts.put(nums[left], counts.get(nums[left]) - 1);
                left++;
                rest = pairs - (counts.get(nums[left]) - 1);
            }
            if (pairs >= k) {
                int works = left + 1; // every start from 0 up to left gives a good subarray
                total += works;
            }
        }
        return total;
    }
}
