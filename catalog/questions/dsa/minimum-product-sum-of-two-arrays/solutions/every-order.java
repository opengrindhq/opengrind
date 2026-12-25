class Solution {
    public long minProductSum(int[] a, int[] b) {
        int n = a.length;
        int[] picks = new int[n];  // which value of a each position takes
        for (int i = 0; i < n; i++) picks[i] = i;
        long best = -1;  // no order added up yet
        do {
            long total = 0;
            for (int i = 0; i < n; i++) {
                total += (long) a[picks[i]] * b[i];
            }
            if (best < 0 || total < best) best = total;
        } while (nextOrder(picks));
        return best;
    }

    // Changes picks to the next order in dictionary order. False when there is none.
    private boolean nextOrder(int[] picks) {
        int left = picks.length - 2;
        while (left >= 0 && picks[left] > picks[left + 1]) left--;
        if (left < 0) return false;
        int right = picks.length - 1;
        while (picks[right] < picks[left]) right--;
        swap(picks, left, right);
        for (int lo = left + 1, hi = picks.length - 1; lo < hi; lo++, hi--) swap(picks, lo, hi);
        return true;
    }

    private void swap(int[] picks, int i, int j) {
        int kept = picks[i];
        picks[i] = picks[j];
        picks[j] = kept;
    }
}
