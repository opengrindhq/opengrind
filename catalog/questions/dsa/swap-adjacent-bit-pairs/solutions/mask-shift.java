class Solution {
    public int swapBitPairs(int n) {
        int evens = n & 0xAAAAAAAA;  // the bits at even positions, the rest 0
        int down = evens >>> 1;
        int odds = n & 0x55555555;   // the bits at odd positions, the rest 0
        int up = odds << 1;
        return down | up;
    }
}
