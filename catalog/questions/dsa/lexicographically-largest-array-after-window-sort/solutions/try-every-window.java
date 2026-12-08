class Solution {
    public int[] largestAfterWindowSort(int[] order, int window) {
        int[] best = null;
        for (int start = 0; start + window <= order.length; start++) {
            int[] candidate = order.clone();
            Arrays.sort(candidate, start, start + window);
            if (best == null || lexGreater(candidate, best)) best = candidate;
        }
        return best;
    }

    private boolean lexGreater(int[] a, int[] b) {
        for (int i = 0; i < a.length; i++) {
            if (a[i] != b[i]) return a[i] > b[i];
        }
        return false;
    }
}
