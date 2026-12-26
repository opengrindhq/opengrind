class Solution {
    public int maxFrequencyElements(int[] nums) {
        int[] counts = new int[nums.length];
        int top = 0;
        for (int i = 0; i < nums.length; i++) {
            int v = nums[i];
            // Scan the whole list again to count the copies of v.
            for (int x : nums) {
                if (x == v) counts[i]++;
            }
            top = Math.max(top, counts[i]);
        }
        int total = 0;
        for (int c : counts) {
            if (c == top) total++;
        }
        return total;
    }
}
