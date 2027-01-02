class Solution {
    public int minOperations(int[] nums) {
        int adds = 0, longest = 0;
        for (int x : nums) {
            int ones = Integer.bitCount(x);
            int digits = 32 - Integer.numberOfLeadingZeros(x);
            adds += ones;
            longest = Math.max(longest, digits);
        }
        // Doubling acts on the whole array, so only the longest number sets how many doublings are needed.
        int doublings = Math.max(longest - 1, 0);
        return adds + doublings;
    }
}
