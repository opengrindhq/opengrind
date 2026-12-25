class Solution {
    public boolean checkPowersOfThree(int n) {
        while (n > 0) {
            // Only the power 1 is not a multiple of 3, and it can be used only once.
            int leftover = n % 3;
            if (leftover == 2) return false;
            // Now 3, 9, 27 act as 1, 3, 9, so it is the same question on a smaller number.
            n /= 3;
        }
        return true;
    }
}
