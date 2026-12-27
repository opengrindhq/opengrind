class Solution {
    public String smallestGoodBase(String n) {
        long limit = Long.parseLong(n);
        for (long base = 2; base < limit; base++) {
            long rest = limit;
            boolean allOnes = true;
            while (rest > 0) {
                long digit = rest % base;
                if (digit != 1) {
                    allOnes = false;
                    break;
                }
                rest /= base;
            }
            if (allOnes) return Long.toString(base);
        }
        return Long.toString(limit - 1);
    }
}
