class Solution {
    public int findGCD(int[] nums) {
        int low = Integer.MAX_VALUE, high = Integer.MIN_VALUE;
        for (int x : nums) {
            low = Math.min(low, x);
            high = Math.max(high, x);
        }
        for (int d = low; d > 0; d--) {
            int lowLeft = low % d;
            int highLeft = high % d;
            if (lowLeft == 0 && highLeft == 0) {
                return d;
            }
        }
        return 1;
    }
}
