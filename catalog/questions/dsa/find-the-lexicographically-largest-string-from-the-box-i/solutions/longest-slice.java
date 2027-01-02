class Solution {
    public String answerString(String word, int numFriends) {
        if (numFriends == 1) return word;
        int n = word.length(), longest = n - numFriends + 1;
        String best = "";
        for (int i = 0; i < n; i++) {
            int end = Math.min(n, i + longest);
            String piece = word.substring(i, end);
            if (piece.compareTo(best) > 0) best = piece;
        }
        return best;
    }
}
