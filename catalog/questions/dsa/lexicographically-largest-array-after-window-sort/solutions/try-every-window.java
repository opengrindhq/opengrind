class Solution {
    public int[] largestAfterWindowSort(int[] order, int window) {
        int[] best = null;
        for (int start = 0; start + window <= order.length; start++) {
            int[] candidate = order.clone();
            Arrays.sort(candidate, start, start + window);
            // Walk to the first position where the two arrays differ.
            int differs = 0;
            while (best != null && differs < order.length - 1 && candidate[differs] == best[differs]) differs++;
            if (best == null || candidate[differs] > best[differs]) best = candidate;
        }
        return best;
    }
}
