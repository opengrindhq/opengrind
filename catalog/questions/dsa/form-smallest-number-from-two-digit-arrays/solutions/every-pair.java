class Solution {
    public int minNumber(int[] nums1, int[] nums2) {
        int best = 100; // larger than any two-digit number
        for (int digit1 : nums1) {
            for (int digit2 : nums2) {
                int number;
                if (digit1 == digit2) {
                    number = digit1;
                } else {
                    number = Math.min(digit1, digit2) * 10 + Math.max(digit1, digit2);
                }
                best = Math.min(best, number);
            }
        }
        return best;
    }
}
