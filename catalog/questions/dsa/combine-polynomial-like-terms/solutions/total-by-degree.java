class Solution {
    public long[][] combineLikeTerms(long[] coefficients, int[] degrees) {
        TreeMap<Integer, Long> totals = new TreeMap<>();
        for (int i = 0; i < coefficients.length; i++) {
            long before = totals.getOrDefault(degrees[i], 0L);
            long total = before + coefficients[i];
            totals.put(degrees[i], total);
        }
        // The map keeps its degrees in order, so walk it backwards: highest first.
        List<long[]> result = new ArrayList<>();
        for (Map.Entry<Integer, Long> entry : totals.descendingMap().entrySet()) {
            int degree = entry.getKey();
            long kept = entry.getValue();
            if (kept != 0) result.add(new long[]{kept, degree});
        }
        return result.toArray(new long[0][]);
    }
}
