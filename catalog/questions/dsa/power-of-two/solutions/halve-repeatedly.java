class Solution {
    public boolean isPowerOfTwo(int n) {
        if (n <= 0) {
            return false; // zero would stay even forever
        }
        while (n % 2 == 0) {
            n /= 2;
        }
        return n == 1;
    }
}
