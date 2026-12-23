class Solution {
    public int[] smallestRange(int[][] nums) {
        TreeSet<Integer> lows = new TreeSet<>();
        for (int[] row : nums) {
            for (int value : row) lows.add(value);
        }
        // {width, low, high} of the narrowest range so far.
        int[] best = null;
        for (int low : lows) {
            // In each list, pick the first number at low or above.
            List<Integer> picks = new ArrayList<>();
            for (int i = 0; i < nums.length; i++) {
                int[] row = nums[i];
                int at = firstAtOrAbove(row, low);
                if (at == row.length) break;
                picks.add(row[at]);
            }
            if (picks.size() < nums.length) continue;
            int high = Collections.max(picks);
            int width = high - low;
            if (best == null || width < best[0] || (width == best[0] && low < best[1])) {
                best = new int[] {width, low, high};
            }
        }
        return new int[] {best[1], best[2]};
    }

    // The position of the first number at low or above, or row.length when there is none.
    private int firstAtOrAbove(int[] row, int low) {
        int from = 0, to = row.length;
        while (from < to) {
            int middle = (from + to) / 2;
            if (row[middle] < low) from = middle + 1;
            else to = middle;
        }
        return from;
    }
}
