import java.util.Arrays;

class Solution {
    public int wordWrap(String[] words, int width) {
        int n = words.length;
        // best[i] is the least cost for the words from i to the end. -1 means not filled yet.
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[n] = 0;
        for (int start = n - 1; start >= 0; start--) {
            int used = 0;  // the line's length so far
            for (int end = start; end < n; end++) {
                if (end > start) used++;  // the space before this word
                used += words[end].length();
                int spare = width - used;
                if (spare < 0) break;  // adding more words only makes the line longer
                int cost = spare * spare * spare;
                int tail = end + 1;
                int after = best[tail];
                int total = cost + after;
                if (best[start] < 0 || total < best[start]) best[start] = total;
            }
        }
        return best[0];
    }
}
