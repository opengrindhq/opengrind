class Solution {
    public int longestSpan(int[] a1, int[] a2) {
        Map<Integer, Integer> first = new HashMap<>();  // each total's first position
        first.put(0, -1);  // 0 comes before the arrays
        int total = 0, best = 0;
        for (int k = 0; k < a1.length; k++) {
            int gain = a1[k] - a2[k];
            total += gain;
            int length = 0;
            if (first.containsKey(total)) {
                int before = first.get(total);
                length = k - before;  // the gains after before, up to k, cancel out
            } else {
                first.put(total, k);  // only the first position, never a later one
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
