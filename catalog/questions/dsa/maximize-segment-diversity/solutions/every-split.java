class Solution {
    public int maxDiversity(int[] values, int k) {
        return bestFrom(values, 0, k);
    }

    // Best total for the values from start to the end, cut into exactly `parts` parts.
    private int bestFrom(int[] values, int start, int parts) {
        int n = values.length;
        Set<Integer> seen = new HashSet<>();
        if (parts == 1) {
            for (int p = start; p < n; p++) seen.add(values[p]);
            return seen.size();
        }
        int best = 0;
        // The next part is values[start..end-1]. Leave one value for each later part.
        for (int end = start + 1; end <= n - parts + 1; end++) {
            seen.add(values[end - 1]);
            int score = seen.size();
            best = Math.max(best, score + bestFrom(values, end, parts - 1));
        }
        return best;
    }
}
