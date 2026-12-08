class Solution {
    public int[] rearrangeBarcodes(int[] barcodes) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int b : barcodes) count.merge(b, 1, Integer::sum);
        // {count, value}: the most common barcode first, ties by value.
        List<int[]> order = new ArrayList<>();
        for (Map.Entry<Integer, Integer> e : count.entrySet()) order.add(new int[] {e.getValue(), e.getKey()});
        order.sort((a, b) -> a[0] != b[0] ? b[0] - a[0] : a[1] - b[1]);
        int n = barcodes.length;
        int[] row = new int[n];
        int pos = 0;
        for (int[] o : order)
            for (int i = 0; i < o[0]; i++) row[pos++] = o[1];
        int half = (n + 1) / 2;
        int[] result = new int[n];
        for (int i = 0; i < half; i++) result[2 * i] = row[i];
        for (int i = half; i < n; i++) result[2 * (i - half) + 1] = row[i];
        return result;
    }
}
