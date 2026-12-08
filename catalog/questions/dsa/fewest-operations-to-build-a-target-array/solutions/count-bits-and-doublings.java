class Solution {
    public int minOperations(int[] nums) {
        int adds = 0, longest = 0;
        for (int x : nums) {
            adds += Integer.bitCount(x);
            longest = Math.max(longest, 32 - Integer.numberOfLeadingZeros(x));
        }
        return adds + Math.max(longest - 1, 0);
    }
}
