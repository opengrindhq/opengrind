class Solution {
    public int[] sizeGapAfterEdges(int n, int[][] edges) {
        int[] group = new int[n];
        for (int i = 0; i < n; i++) group[i] = i;
        int[] result = new int[edges.length];
        for (int i = 0; i < edges.length; i++) {
            int kept = group[edges[i][0]], old = group[edges[i][1]];
            if (kept != old) {
                for (int city = 0; city < n; city++) {
                    if (group[city] == old) group[city] = kept;
                }
            }
            // Count every group again from the labels.
            int[] size = new int[n];
            for (int city = 0; city < n; city++) size[group[city]]++;
            int even = 0, odd = 0;
            for (int count : size) {
                if (count >= 2) {
                    if (count % 2 == 0) even++; else odd++;
                }
            }
            int gap = Math.abs(even - odd);
            result[i] = gap;
        }
        return result;
    }
}
