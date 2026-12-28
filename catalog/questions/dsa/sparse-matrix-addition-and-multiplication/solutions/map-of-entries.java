class SparseMatrix {
    // The key of position (r, c) is r * 1000 + c, so keys in order are positions by row, then column.
    private final TreeMap<Integer, Integer> values = new TreeMap<>();

    public SparseMatrix(int rows, int cols, int[][] entries) {
        for (int[] e : entries) values.put(e[0] * 1000 + e[1], e[2]);
    }

    public int[][] add(int[][] other) {
        TreeMap<Integer, Integer> sums = new TreeMap<>(values); // a copy, so the stored matrix never changes
        for (int[] e : other) sums.merge(e[0] * 1000 + e[1], e[2], Integer::sum);
        return triples(sums);
    }

    public int[][] multiply(int[][] other, int otherCols) {
        Map<Integer, List<int[]>> byRow = groupByRow(other);
        TreeMap<Integer, Integer> total = new TreeMap<>();
        for (Map.Entry<Integer, Integer> entry : values.entrySet()) {
            int i = entry.getKey() / 1000, k = entry.getKey() % 1000, a = entry.getValue();
            List<int[]> row = byRow.getOrDefault(k, List.of()); // the only entries that a value in column k meets
            for (int[] e : row) {
                int j = e[0], b = e[1];
                int product = a * b;
                total.merge(i * 1000 + j, product, Integer::sum);
            }
        }
        return triples(total);
    }

    private static Map<Integer, List<int[]>> groupByRow(int[][] other) {
        Map<Integer, List<int[]>> grouped = new HashMap<>();
        for (int[] e : other) grouped.computeIfAbsent(e[0], r -> new ArrayList<>()).add(new int[]{e[1], e[2]});
        return grouped;
    }

    private static int[][] triples(TreeMap<Integer, Integer> total) {
        List<int[]> kept = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : total.entrySet()) {
            int key = entry.getKey(), v = entry.getValue();
            if (v != 0) kept.add(new int[]{key / 1000, key % 1000, v});
        }
        return kept.toArray(new int[0][]);
    }
}
