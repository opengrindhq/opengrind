class Solution {
    public int[] countPairs(int n, int[][] edges, int[] queries) {
        int[] degree = new int[n + 1];
        Map<Long, Integer> shared = new HashMap<>();
        for (int[] e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
            long key = (long) Math.min(e[0], e[1]) * (n + 1) + Math.max(e[0], e[1]);
            shared.merge(key, 1, Integer::sum);
        }
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            int count = 0;
            for (int a = 1; a <= n; a++) {
                for (int b = a + 1; b <= n; b++) {
                    int both = shared.getOrDefault((long) a * (n + 1) + b, 0);
                    int load = degree[a] + degree[b] - both;
                    if (load > q) {
                        count++;
                    }
                }
            }
            answers[i] = count;
        }
        return answers;
    }
}
