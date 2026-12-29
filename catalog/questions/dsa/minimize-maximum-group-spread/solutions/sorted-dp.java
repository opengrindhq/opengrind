class Solution {
    public int minMaxSpread(int[] photos, int k) {
        int[] a = photos.clone();
        Arrays.sort(a);
        int n = a.length;
        final int INF = Integer.MAX_VALUE;
        // best[j]: the smallest error when the first j sorted photos are split. INF while they are too few for a group.
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int i = k; i <= n; i++) {
            int newest = a[i - 1]; // the last photo of the last group
            int last = i - k; // the latest start that leaves k photos in the last group
            for (int j = 0; j <= last; j++) {
                if (best[j] < INF) {
                    int spread = newest - a[j]; // the error of the last group, if it starts at photo j
                    int score = Math.max(best[j], spread); // the error of the whole split
                    best[i] = Math.min(best[i], score);
                }
            }
        }
        return best[n];
    }
}
