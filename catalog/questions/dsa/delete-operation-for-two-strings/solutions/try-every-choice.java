class Solution {
    private String word1, word2;

    public int minDistance(String word1, String word2) {
        this.word1 = word1;
        this.word2 = word2;
        int answer = go(0, 0);
        return answer;
    }

    // The fewest steps that make word1 from letter i on and word2 from letter j on equal.
    private int go(int i, int j) {
        String move;
        int fewest;
        if (i == word1.length()) {
            fewest = word2.length() - j; // delete every letter left in word2
        } else if (j == word2.length()) {
            fewest = word1.length() - i; // delete every letter left in word1
        } else if (word1.charAt(i) == word2.charAt(j)) {
            move = "keep";
            fewest = go(i + 1, j + 1);
        } else {
            move = "word1";
            int drop1 = go(i + 1, j);
            move = "word2";
            int drop2 = go(i, j + 1);
            fewest = 1 + Math.min(drop1, drop2);
        }
        return fewest;
    }
}
