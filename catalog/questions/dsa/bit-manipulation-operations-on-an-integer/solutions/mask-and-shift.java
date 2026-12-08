class Solution {
    public int[] bitOperations(int n, int i) {
        int mask = 1 << i;
        return new int[]{(n & mask) != 0 ? 1 : 0, n | mask, n & ~mask, n ^ mask, Integer.bitCount(n)};
    }
}
