class Solution {
    public int[] smallestKDistinctWindow(int[] values, int k) {
        int[] best = null;
        int n = values.length;
        for (int left = 0; left < n; left++) {
            HashSet<Integer> seen = new HashSet<>();
            for (int right = left; right < n; right++) {
                seen.add(values[right]);
                if (seen.size() == k) {
                    int length = right - left + 1;
                    if (best == null || length < best[1] - best[0] + 1) best = new int[]{left, right};
                    break;
                }
            }
        }
        return best == null ? new int[]{-1, -1} : best;
    }
}
