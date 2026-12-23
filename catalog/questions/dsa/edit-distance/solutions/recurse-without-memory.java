class Solution {
    private String word1, word2;

    public int minDistance(String word1, String word2) {
        this.word1 = word1;
        this.word2 = word2;
        int answer = go(0, 0);
        return answer;
    }

    // The fewest changes that turn word1 from letter i on into word2 from letter j on.
    private int go(int i, int j) {
        String move;
        int fewest;
        if (i == word1.length()) {
            fewest = word2.length() - j; // add every letter still wanted
        } else if (j == word2.length()) {
            fewest = word1.length() - i; // remove every letter still there
        } else if (word1.charAt(i) == word2.charAt(j)) {
            move = "keep";
            fewest = go(i + 1, j + 1);
        } else {
            move = "remove";
            int remove = go(i + 1, j);
            move = "add";
            int add = go(i, j + 1);
            move = "swap";
            int swap = go(i + 1, j + 1);
            fewest = 1 + Math.min(remove, Math.min(add, swap));
        }
        return fewest;
    }
}
