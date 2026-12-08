class Solution {
    public int toggleRightmostBits(int n, int k) {
        long mask = (1L << k) - 1;
        return (int) (n ^ mask);
    }
}
