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
        int half = (n + 1) / 2;  // how many even positions there are
        int[] result = new int[n];
        for (int i = 0; i < half; i++) {
            int slot = 2 * i;
            result[slot] = row[i];
        }
        for (int i = half; i < n; i++) {
            int left = i - half;  // row[left] and row[left + 1] are the neighbours
            int slot = 2 * left + 1;
            result[slot] = row[i];
        }
        return result;
    }
}
