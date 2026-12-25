class Solution {
    public int countGoodStrings(int low, int high, int zero, int one) {
        final int MOD = 1_000_000_007;
        int[] ways = new int[high + 1];
        ways[0] = 1; // the empty string
        for (int length = 1; length <= high; length++) {
            // Take off the last block. A block longer than the string adds nothing.
            int fromZero = length >= zero ? ways[length - zero] : 0;
            int fromOne = length >= one ? ways[length - one] : 0;
            int count = (fromZero + fromOne) % MOD; // two counts below MOD still fit in an int
            ways[length] = count;
        }
        int total = 0;
        for (int length = low; length <= high; length++) {
            total = (total + ways[length]) % MOD;
        }
        return total;
    }
}
