class Solution {
    public char findKthBit(int n, int k) {
        boolean flipped = false;
        while (n > 1) {
            int middle = 1 << (n - 1);
            if (k == middle) {
                return flipped ? '0' : '1';
            }
            if (k > middle) {
                // The right half is the left half read backwards, with every bit changed.
                k = (1 << n) - k;
                flipped = !flipped;
            }
            n--;
        }
        return flipped ? '1' : '0';
    }
}
