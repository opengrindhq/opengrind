class Solution {
    public long minTransportCost(int[] weights, int[] categories) {
        int zeroCount = 0;
        for (int c : categories) {
            if (c == 0) zeroCount++;
        }
        int n = weights.length - zeroCount;
        if (zeroCount != n) return -1;
        int[] zeros = new int[n];
        int[] ones = new int[n];
        int z = 0, o = 0;
        for (int i = 0; i < weights.length; i++) {
            if (categories[i] == 0) zeros[z++] = weights[i];
            else ones[o++] = weights[i];
        }
        int[] perm = new int[n];  // which item of ones each item of zeros takes
        for (int i = 0; i < n; i++) perm[i] = i;
        int[] partners = new int[n];
        int[] costs = new int[n];
        long best = -1;  // no pairing added up yet
        do {
            long total = 0;
            for (int i = 0; i < n; i++) {
                partners[i] = ones[perm[i]];
                costs[i] = Math.max(zeros[i], partners[i]);
                total += costs[i];
            }
            if (best < 0 || total < best) best = total;
        } while (nextPerm(perm));
        return best;
    }

    // Changes perm to the next arrangement in dictionary order. False when there is none.
    private boolean nextPerm(int[] perm) {
        int left = perm.length - 2;
        while (left >= 0 && perm[left] > perm[left + 1]) left--;
        if (left < 0) return false;
        int right = perm.length - 1;
        while (perm[right] < perm[left]) right--;
        exchange(perm, left, right);
        for (int lo = left + 1, hi = perm.length - 1; lo < hi; lo++, hi--) exchange(perm, lo, hi);
        return true;
    }

    private void exchange(int[] perm, int i, int j) {
        int kept = perm[i];
        perm[i] = perm[j];
        perm[j] = kept;
    }
}
