class Solution {
    public String categoryHighestAverage(String[] categories, int[] values) {
        Map<String, long[]> totals = new LinkedHashMap<>();
        for (int i = 0; i < categories.length; i++) {
            long[] t = totals.computeIfAbsent(categories[i], k -> new long[2]);
            t[0] += values[i];
            t[1] += 1;
        }
        String best = null;
        long bestSum = 0, bestCount = 1;
        for (Map.Entry<String, long[]> e : totals.entrySet()) {
            long s = e.getValue()[0], c = e.getValue()[1];
            if (best == null || s * bestCount > bestSum * c) {
                best = e.getKey();
                bestSum = s;
                bestCount = c;
            }
        }
        return best;
    }
}
