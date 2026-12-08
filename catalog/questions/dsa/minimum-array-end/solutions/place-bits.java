class Solution {
    public long minEnd(int n, int x) {
        long bits = x;
        long remaining = (long) n - 1;
        long result = bits;
        for (int bit = 0; remaining > 0; bit++) {
            if (((bits >> bit) & 1) == 0) {
                if ((remaining & 1) == 1) result |= 1L << bit;
                remaining >>= 1;
            }
        }
        return result;
    }
}
