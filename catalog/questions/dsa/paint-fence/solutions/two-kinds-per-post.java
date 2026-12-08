class Solution {
    public int countFenceWays(int n, int k) {
        if (n == 1) {
            return k;
        }
        // same: fences whose last two posts match. diff: fences whose last two posts differ.
        long same = k, diff = (long) k * (k - 1);
        for (int i = 0; i < n - 2; i++) {
            long nextSame = diff;
            long nextDiff = (same + diff) * (k - 1);
            same = nextSame;
            diff = nextDiff;
        }
        return (int) (same + diff);
    }
}
