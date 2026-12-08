class Solution {
    public int wordWrap(String[] words, int width) {
        int n = words.length;
        // best[i] is the least cost for the words from i to the end.
        long[] best = new long[n + 1];
        for (int start = n - 1; start >= 0; start--) {
            long bestHere = -1;
            int used = -1;
            for (int end = start; end < n; end++) {
                used += words[end].length() + 1;
                if (used > width) break;
                long spare = width - used;
                long cost = spare * spare * spare;
                long candidate = cost + best[end + 1];
                if (bestHere < 0 || candidate < bestHere) bestHere = candidate;
            }
            best[start] = bestHere;
        }
        return (int) best[0];
    }
}
