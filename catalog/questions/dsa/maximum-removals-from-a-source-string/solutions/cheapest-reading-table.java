class Solution {
    public int maxRemovals(String source, String pattern, int[] targetIndices) {
        final int INF = 1_000_000_000;
        int n = source.length();
        int[] allowed = new int[n];
        for (int i : targetIndices) {
            allowed[i] = 1;
        }
        // best[k]: fewest allowed indexes used to read the first k characters of the pattern, from the source so far.
        int[] best = new int[n + 1];
        for (int p = 0; p < pattern.length(); p++) {
            char ch = pattern.charAt(p);
            // Reading this character at index i costs one more when i is an allowed index.
            int[] next = new int[n + 1];
            next[0] = INF;
            for (int i = 0; i < n; i++) {
                int step = (source.charAt(i) == ch && best[i] < INF) ? best[i] + allowed[i] : INF;
                next[i + 1] = Math.min(next[i], step);
            }
            best = next;
        }
        return targetIndices.length - best[n];
    }
}
