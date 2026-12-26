class Solution {
    public long maximumImportance(int n, int[][] roads) {
        int[] degree = new int[n];
        for (int[] road : roads) {
            int a = road[0], b = road[1];
            degree[a]++;
            degree[b]++;
        }
        // Cities in increasing order of roads; the city with the most roads takes the largest value.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(degree[x], degree[y]));
        long total = 0;
        for (int value = 1; value <= n; value++) {
            int city = order[value - 1];
            long added = (long) value * degree[city];
            total += added;
        }
        return total;
    }
}
