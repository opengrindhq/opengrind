class Solution {
    public String answerString(String word, int numFriends) {
        int n = word.length(), others = numFriends - 1;
        String best = "";
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                int before = i, after = n - j;
                // A side with letters needs at least one friend, and every friend needs at least one letter.
                int fewest = (before > 0 ? 1 : 0) + (after > 0 ? 1 : 0);
                int most = before + after;
                if (fewest <= others && others <= most) {
                    String piece = word.substring(i, j);
                    if (piece.compareTo(best) > 0) best = piece;
                }
            }
        }
        return best;
    }
}
