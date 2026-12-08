class Solution {
    public int longestSpan(int[] a1, int[] a2) {
        Map<Integer, Integer> first = new HashMap<>();
        first.put(0, -1);
        int total = 0, best = 0;
        for (int k = 0; k < a1.length; k++) {
            total += a1[k] - a2[k];
            if (first.containsKey(total)) {
                best = Math.max(best, k - first.get(total));
            } else {
                first.put(total, k);
            }
        }
        return best;
    }
}
