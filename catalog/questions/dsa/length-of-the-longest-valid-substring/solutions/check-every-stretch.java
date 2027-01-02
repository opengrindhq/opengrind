class Solution {
    public int longestValidSubstring(String word, String[] forbidden) {
        int n = word.length();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int stop = start;
            // Once a forbidden string fits, every longer stretch from this start contains it too.
            while (stop < n && isValid(word.substring(start, stop + 1), forbidden)) {
                stop++;
            }
            int length = stop - start;
            best = Math.max(best, length);
        }
        return best;
    }

    private boolean isValid(String stretch, String[] forbidden) {
        for (String piece : forbidden) {
            if (stretch.contains(piece)) return false;
        }
        return true;
    }
}
