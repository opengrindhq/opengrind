class Solution {
    public int rightmostSetBit(int n) {
        int lowest = n & -n;
        return 32 - Integer.numberOfLeadingZeros(lowest);
    }
}
