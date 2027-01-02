class Solution {
    public int leastHammingDistance(int[] source, int[] target, int[][] allowedSwaps) {
        int n = source.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int[] pair : allowedSwaps) {
            int ra = find(parent, pair[0]), rb = find(parent, pair[1]);
            parent[ra] = rb;
        }
        int[] group = new int[n];
        for (int i = 0; i < n; i++) group[i] = find(parent, i);

        // How many copies of each value the source offers inside each group.
        // One number holds the group and the value: values stay below 200001.
        Map<Long, Integer> available = new HashMap<>();
        for (int i = 0; i < n; i++) {
            long key = group[i] * 200001L + source[i];
            available.merge(key, 1, Integer::sum);
        }

        int matched = 0;
        for (int i = 0; i < n; i++) {
            long key = group[i] * 200001L + target[i];
            int copies = available.getOrDefault(key, 0);
            if (copies > 0) {
                available.put(key, copies - 1); // this copy is used up
                matched++;
            }
        }
        return n - matched;
    }

    private static int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
