class Solution {
    public int flipBits(int num, int[] positions) {
        int result = num;
        for (int p : positions) {
            int mask = 1 << (p - 1); // a single 1, at position p
            int flipped = result ^ mask;
            result = flipped;
        }
        return result;
    }
}
