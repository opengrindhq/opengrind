class Solution {
    public long minCost(int[] arr, int[] brr, long k) {
        int n = arr.length;
        int[] perm = new int[n];  // which position of arr each place takes its value from
        for (int i = 0; i < n; i++) perm[i] = i;
        int[] order = new int[n];
        long best = -1;  // no order added up yet
        do {
            long gapTotal = 0;
            for (int i = 0; i < n; i++) {
                order[i] = arr[perm[i]];
                gapTotal += Math.abs((long) order[i] - brr[i]);
            }
            // Leaving arr as it is needs no payment. Any other order takes one rearrangement.
            long payment = Arrays.equals(order, arr) ? 0 : k;
            long total = payment + gapTotal;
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
