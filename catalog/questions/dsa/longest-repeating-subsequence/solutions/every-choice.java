class Solution {
    public int longestRepeatingSubsequence(String text) {
        return best(text, 0, 0);
    }

    // i and j are the next index each copy may use.
    private int best(String text, int i, int j) {
        int n = text.length();
        if (i == n || j == n) {
            return 0;
        }
        int skipFirst = best(text, i + 1, j);
        int skipSecond = best(text, i, j + 1);
        int take = 0;
        if (i != j && text.charAt(i) == text.charAt(j)) {
            // The same letter at two indexes: both copies use it.
            take = 1 + best(text, i + 1, j + 1);
        }
        int answer = Math.max(take, Math.max(skipFirst, skipSecond));
        return answer;
    }
}
