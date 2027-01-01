class Solution {
    public int numberOfSpecialChars(String word) {
        boolean[] lowers = new boolean[26];
        boolean[] uppers = new boolean[26];
        for (int k = 0; k < word.length(); k++) {
            char c = word.charAt(k);
            if (Character.isLowerCase(c)) {
                lowers[c - 'a'] = true;
            } else {
                uppers[c - 'A'] = true;
            }
        }
        int count = 0;
        for (int i = 0; i < 26; i++) {
            if (lowers[i] && uppers[i]) count++;
        }
        return count;
    }
}
