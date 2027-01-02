class Solution {
    public int maxPathLength(int[][] coordinates, int k) {
        int n = coordinates.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (p, q) -> Integer.compare(coordinates[p][0], coordinates[q][0]));
        // before[end]: the most points in a path that ends at point end.
        int[] before = new int[n];
        for (int a = 0; a < n; a++) {
            int end = order[a];
            int lead = 0;  // the longest path ending lower left of it
            for (int b = 0; b < a; b++) {
                int q = order[b];
                if (coordinates[q][0] < coordinates[end][0] && coordinates[q][1] < coordinates[end][1]) {
                    lead = Math.max(lead, before[q]);
                }
            }
            before[end] = lead + 1;
        }
        // after[start]: the most points in a path that starts at point start.
        int[] after = new int[n];
        for (int a = n - 1; a >= 0; a--) {
            int start = order[a];
            int tail = 0;  // the longest path starting upper right of it
            for (int b = a + 1; b < n; b++) {
                int q = order[b];
                if (coordinates[q][0] > coordinates[start][0] && coordinates[q][1] > coordinates[start][1]) {
                    tail = Math.max(tail, after[q]);
                }
            }
            after[start] = tail + 1;
        }
        return before[k] + after[k] - 1;
    }
}
