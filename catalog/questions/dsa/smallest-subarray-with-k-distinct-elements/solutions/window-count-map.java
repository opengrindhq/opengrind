class Solution {
    public int[] smallestKDistinctWindow(int[] values, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        int left = 0;
        int[] best = null;
        for (int right = 0; right < values.length; right++) {
            counts.merge(values[right], 1, Integer::sum);
            while (counts.size() > k) {
                int y = values[left];
                if (counts.merge(y, -1, Integer::sum) == 0) counts.remove(y);
                left++;
            }
            if (counts.size() == k) {
                while (counts.get(values[left]) > 1) {
                    counts.merge(values[left], -1, Integer::sum);
                    left++;
                }
                int length = right - left + 1;
                if (best == null || length < best[1] - best[0] + 1) best = new int[]{left, right};
            }
        }
        return best == null ? new int[]{-1, -1} : best;
    }
}
