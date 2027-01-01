class Solution {
    public String categoryHighestAverage(String[] categories, int[] values) {
        // category -> {total, number of rows}, in order of first appearance
        Map<String, long[]> totals = new LinkedHashMap<>();
        for (int i = 0; i < categories.length; i++) {
            long[] entry = totals.computeIfAbsent(categories[i], k -> new long[2]);
            entry[0] += values[i];
            entry[1] += 1;
        }
        String best = categories[0];
        long bestTotal = totals.get(best)[0], bestCount = totals.get(best)[1];
        for (Map.Entry<String, long[]> e : totals.entrySet()) {
            long rivalTotal = e.getValue()[0], rivalCount = e.getValue()[1];
            // rivalTotal / rivalCount > bestTotal / bestCount, without dividing
            long rivalScaled = rivalTotal * bestCount;
            long bestScaled = bestTotal * rivalCount;
            if (rivalScaled > bestScaled) {
                best = e.getKey();
                bestTotal = rivalTotal;
                bestCount = rivalCount;
            }
        }
        return best;
    }
}
