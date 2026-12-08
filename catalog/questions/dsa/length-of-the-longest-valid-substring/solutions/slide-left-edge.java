class Solution {
    public int longestValidSubstring(String word, String[] forbidden) {
        Set<String> banned = new HashSet<>(Arrays.asList(forbidden));
        int longestPiece = 0;
        for (String piece : forbidden) {
            longestPiece = Math.max(longestPiece, piece.length());
        }
        int start = 0, best = 0;
        for (int end = 0; end < word.length(); end++) {
            for (int size = 1; size <= Math.min(longestPiece, end + 1); size++) {
                if (banned.contains(word.substring(end - size + 1, end + 1))) {
                    start = Math.max(start, end - size + 2);
                }
            }
            best = Math.max(best, end - start + 1);
        }
        return best;
    }
}
