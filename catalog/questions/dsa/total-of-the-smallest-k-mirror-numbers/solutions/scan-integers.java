class Solution {
    private boolean readsSameInBase(long x, int base) {
        int[] digits = new int[64];
        int count = 0;
        while (x > 0) {
            digits[count++] = (int) (x % base);
            x /= base;
        }
        for (int i = 0, j = count - 1; i < j; i++, j--) {
            if (digits[i] != digits[j]) return false;
        }
        return true;
    }

    public long kMirror(int k, int n) {
        long total = 0;
        long x = 0;
        for (int found = 1; found <= n; found++) {
            // Test every integer after the last one kept, in both bases.
            x++;
            while (!(readsSameInBase(x, 10) && readsSameInBase(x, k))) x++;
            total += x;
        }
        return total;
    }
}
