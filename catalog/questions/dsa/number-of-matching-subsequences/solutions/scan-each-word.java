class Solution {
    public int numMatchingSubseq(String s, String[] words) {
        int count = 0;
        for (String word : words) {
            int matched = 0;
            for (int i = 0; i < s.length(); i++) {
                char ch = s.charAt(i);
                char needed = matched < word.length() ? word.charAt(matched) : '\0'; // '\0' once the word is complete
                if (ch == needed) {
                    matched++;
                }
            }
            if (matched == word.length()) {
                count++;
            }
        }
        return count;
    }
}
