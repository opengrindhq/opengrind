class Solution {
    public long[][] combineLikeTerms(long[] coefficients, int[] degrees) {
        TreeMap<Integer, Long> totals = new TreeMap<>();
        for (int i = 0; i < coefficients.length; i++) {
            totals.merge(degrees[i], coefficients[i], Long::sum);
        }
        List<long[]> rows = new ArrayList<>();
        for (Map.Entry<Integer, Long> entry : totals.descendingMap().entrySet()) {
            if (entry.getValue() != 0) rows.add(new long[]{entry.getValue(), entry.getKey()});
        }
        return rows.toArray(new long[0][]);
    }
}
