class Solution {
    public long maximumImportance(int n, int[][] roads) {
        int[] degree = new int[n];
        for (int[] r : roads) {
            degree[r[0]]++;
            degree[r[1]]++;
        }
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(degree[a], degree[b]));
        long total = 0;
        for (int i = 0; i < n; i++) total += (long) (i + 1) * degree[order[i]];
        return total;
    }
}
