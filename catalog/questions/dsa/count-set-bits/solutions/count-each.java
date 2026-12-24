class Solution {
    public int countSetBits(int n) {
        long total = 0;
        for (int i = 1; i <= n; i++) {
            int ones = Integer.bitCount(i);
            total += ones;
        }
        return (int) (total % 1000000007L);
    }
}
