class Solution {
    public int rightmostSetBit(int n) {
        int rightmost = n & -n;
        return 32 - Integer.numberOfLeadingZeros(rightmost);
    }
}
