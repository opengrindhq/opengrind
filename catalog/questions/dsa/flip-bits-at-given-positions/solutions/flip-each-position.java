class Solution {
    public int flipBits(int num, int[] positions) {
        int result = num;
        for (int p : positions) result ^= 1 << (p - 1);
        return result;
    }
}
