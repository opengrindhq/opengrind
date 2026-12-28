class Solution {
    public String findTheString(int[][] lcp) {
        int n = lcp.length;
        char[] word = new char[n];
        Arrays.fill(word, '?');
        int letters = 0;
        // A position without a letter gets the smallest unused one, and so does every position that must match it.
        for (int i = 0; i < n; i++) {
            if (word[i] != '?') continue;
            if (letters == 26) return "";
            char letter = (char) ('a' + letters);
            letters++;
            word[i] = letter;
            for (int j = i + 1; j < n; j++)
                if (word[j] == '?' && lcp[i][j] > 0) word[j] = letter;
        }
        // Rebuild the table from this word, last row first, and compare every row with the input.
        int[] below = new int[n + 1];
        for (int r = n - 1; r >= 0; r--) {
            int[] row = new int[n + 1];
            for (int c = n - 1; c >= 0; c--) {
                if (word[r] == word[c]) {
                    int after = below[c + 1];
                    int shared = after + 1;
                    row[c] = shared;
                }
            }
            for (int c = 0; c < n; c++)
                if (row[c] != lcp[r][c]) return "";
            below = row;
        }
        return new String(word);
    }
}
