class Solution {
    public String smallestWord(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        int size = n + m - 1;
        char[] word = new char[size];
        Arrays.fill(word, 'a');
        boolean[] fixed = new boolean[size];
        // Every T clue fixes its whole window. Two clues that disagree make the answer impossible.
        for (int i = 0; i < n; i++) {
            if (str1.charAt(i) == 'T') {
                for (int j = 0; j < m; j++) {
                    int p = i + j;
                    if (fixed[p] && word[p] != str2.charAt(j)) return "";
                    word[p] = str2.charAt(j);
                    fixed[p] = true;
                }
            }
        }
        // An F clue fails only when its window spells str2. Break it at its last free letter, which is
        // the smallest change to the word.
        for (int i = 0; i < n; i++) {
            String window = new String(word, i, m);
            if (str1.charAt(i) == 'F' && window.equals(str2)) {
                int last = i + m - 1;
                while (last >= i && fixed[last]) last--;
                if (last < i) return "";
                word[last] = 'b';
                fixed[last] = true;
            }
        }
        return new String(word);
    }
}
