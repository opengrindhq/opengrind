class SparseMatrix {
    private final TreeMap<Integer, Integer> values = new TreeMap<>();

    public SparseMatrix(int rows, int cols, int[][] entries) {
        for (int[] e : entries) values.put(e[0] * 1000 + e[1], e[2]);
    }

    public int[][] add(int[][] other) {
        TreeMap<Integer, Integer> total = new TreeMap<>(values);
        for (int[] e : other) total.merge(e[0] * 1000 + e[1], e[2], Integer::sum);
        return triples(total);
    }

    public int[][] multiply(int[][] other, int otherCols) {
        Map<Integer, List<int[]>> byRow = new HashMap<>();
        for (int[] e : other) byRow.computeIfAbsent(e[0], k -> new ArrayList<>()).add(new int[]{e[1], e[2]});
        TreeMap<Integer, Integer> product = new TreeMap<>();
        for (Map.Entry<Integer, Integer> en : values.entrySet()) {
            int i = en.getKey() / 1000, k = en.getKey() % 1000, v = en.getValue();
            for (int[] b : byRow.getOrDefault(k, new ArrayList<>()))
                product.merge(i * 1000 + b[0], v * b[1], Integer::sum);
        }
        return triples(product);
    }

    private static int[][] triples(Map<Integer, Integer> m) {
        List<int[]> out = new ArrayList<>();
        for (Map.Entry<Integer, Integer> en : m.entrySet())
            if (en.getValue() != 0) out.add(new int[]{en.getKey() / 1000, en.getKey() % 1000, en.getValue()});
        return out.toArray(new int[0][]);
    }
}
