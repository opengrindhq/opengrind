class Solution {
    public int longestValidSubstring(String word, String[] forbidden) {
        Set<String> banned = new HashSet<>(Arrays.asList(forbidden));
        int longestPiece = 0;
        for (String text : forbidden) {
            longestPiece = Math.max(longestPiece, text.length());
        }
        int start = 0, best = 0;  // the stretch runs from start to the current letter
        for (int end = 0; end < word.length(); end++) {
            int hit = -1;  // where a forbidden string that ends here begins: the last such place, or -1 for none
            for (int size = 1; size <= Math.min(longestPiece, end + 1); size++) {
                int first = end - size + 1;
                String piece = word.substring(first, end + 1);
                if (banned.contains(piece)) {
                    hit = Math.max(hit, first);
                }
            }
            start = Math.max(start, hit + 1);
            int length = end - start + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
