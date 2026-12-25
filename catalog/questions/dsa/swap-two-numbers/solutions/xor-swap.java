class Solution {
    public int[] swapTwoNumbers(int x, int y) {
        // Now x marks the binary columns where the two old values differ.
        x ^= y;
        // Flipping the old y in those columns gives the old x.
        y ^= x;
        // Flipping the old x, now in y, in those columns gives the old y.
        x ^= y;
        return new int[]{x, y};
    }
}
