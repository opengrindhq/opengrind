class Solution {
    public int binaryGap(int n) {
        int best = 0;
        int last = -1;
        int position = 0;
        while (n > 0) {
            if ((n & 1) == 1) {
                if (last >= 0) {
                    best = Math.max(best, position - last);
                }
                last = position;
            }
            n >>= 1;
            position++;
        }
        return best;
    }
}
