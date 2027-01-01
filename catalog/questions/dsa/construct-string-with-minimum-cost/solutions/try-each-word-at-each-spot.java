class Solution {
    public int minimumCost(String target, String[] words, int[] costs) {
        int n = target.length();
        long inf = Long.MAX_VALUE / 4;
        long[] best = new long[n + 1]; // best[i] is the cheapest cost of building the first i letters
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == inf) continue;
            for (int w = 0; w < words.length; w++) {
                int end = start + words[w].length();
                long total = best[start] + costs[w];
                if (end <= n && total < best[end] && target.startsWith(words[w], start)) {
                    best[end] = total;
                }
            }
        }
        return best[n] == inf ? -1 : (int) best[n];
    }
}
