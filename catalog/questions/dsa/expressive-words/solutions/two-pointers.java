class Solution {
    public int expressiveWords(String s, String[] words) {
        int count = 0;
        for (String word : words) {
            if (stretchy(s, word)) {
                count++;
            }
        }
        return count;
    }

    private static boolean stretchy(String s, String word) {
        int n = s.length(), m = word.length();
        int i = 0, j = 0;
        while (i < n && j < m) {
            char letter = s.charAt(i), other = word.charAt(j);
            if (letter != other) {
                return false;
            }
            // Measure the run of this letter in s and in the word.
            int iEnd = i, jEnd = j;
            while (iEnd < n && s.charAt(iEnd) == letter) iEnd++;
            while (jEnd < m && word.charAt(jEnd) == letter) jEnd++;
            int inS = iEnd - i, inWord = jEnd - j;
            // Equal runs match. Otherwise the word's run must grow to three or more letters.
            if (inWord != inS && (inS < 3 || inWord > inS)) {
                return false;
            }
            i = iEnd;
            j = jEnd;
        }
        // Both strings must be used up: a leftover run has no partner.
        return i == n && j == m;
    }
}
