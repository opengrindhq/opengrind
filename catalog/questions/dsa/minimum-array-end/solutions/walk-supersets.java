class Solution {
    public long minEnd(int n, int x) {
        long value = x;
        for (int i = 0; i < n - 1; i++) {
            value++;
            long kept = value & x;
            while (kept != x) {
                value++;
                kept = value & x;
            }
        }
        return value;
    }
}
