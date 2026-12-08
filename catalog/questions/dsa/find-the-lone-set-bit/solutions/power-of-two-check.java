class Solution {
    public int findLoneSetBit(int n) {
        if (n > 0 && (n & (n - 1)) == 0) {
            return 32 - Integer.numberOfLeadingZeros(n);
        }
        return -1;
    }
}
