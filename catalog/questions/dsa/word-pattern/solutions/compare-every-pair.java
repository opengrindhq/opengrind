class Solution {
    public boolean wordPattern(String pattern, String s) {
        String[] words = s.split(" ");
        if (words.length != pattern.length()) {
            return false;
        }
        int m = words.length;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                boolean sameLetter = pattern.charAt(i) == pattern.charAt(j);
                boolean sameWord = words[i].equals(words[j]);
                if (sameLetter != sameWord) {
                    return false;
                }
            }
        }
        return true;
    }
}
