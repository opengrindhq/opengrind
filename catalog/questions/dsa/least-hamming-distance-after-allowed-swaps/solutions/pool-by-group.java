class Solution {
    public int leastHammingDistance(int[] source, int[] target, int[][] allowedSwaps) {
        int n = source.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int[] swap : allowedSwaps) {
            parent[find(parent, swap[0])] = find(parent, swap[1]);
        }

        Map<Long, Integer> available = new HashMap<>();
        for (int i = 0; i < n; i++) {
            long key = (long) find(parent, i) * 200001L + source[i];
            available.merge(key, 1, Integer::sum);
        }
        int matched = 0;
        for (int i = 0; i < n; i++) {
            long key = (long) find(parent, i) * 200001L + target[i];
            int count = available.getOrDefault(key, 0);
            if (count > 0) {
                available.put(key, count - 1);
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
