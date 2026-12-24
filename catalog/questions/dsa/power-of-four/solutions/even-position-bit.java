class Solution {
    public boolean isPowerOfFour(int n) {
        if (n <= 0) {
            return false;
        }
        int below = n - 1;      // the lowest 1 becomes 0, and the 0s after it become 1s
        int shared = n & below; // n without its lowest 1
        if (shared != 0) {
            return false;       // n has a second 1
        }
        int evens = 0x55555555; // a 1 at every even position: 0, 2, 4, up to 30
        int kept = n & evens;   // the only 1 of n, if its position is even
        return kept != 0;
    }
}
