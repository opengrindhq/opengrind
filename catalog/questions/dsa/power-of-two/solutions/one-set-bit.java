class Solution {
    public boolean isPowerOfTwo(int n) {
        if (n <= 0) {
            return false;
        }
        int below = n - 1;      // the lowest 1 becomes 0, and the 0s after it become 1s
        int shared = n & below; // n without its lowest 1
        return shared == 0;
    }
}
