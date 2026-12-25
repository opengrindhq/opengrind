class Solution {
    public int countPrefixes(String[] words, String s) {
        int count = 0;
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            // True only when every letter of word agrees with the front of s. A longer word is never a prefix.
            if (s.startsWith(word)) {
                count++;
            }
        }
        return count;
    }
}
