class Solution {
    public int isPrefixOfWord(String sentence, String searchWord) {
        int m = searchWord.length();
        int number = 1;
        int start = 0;
        while (start < sentence.length()) {
            int end = sentence.indexOf(' ', start);
            if (end == -1) {
                end = sentence.length();
            }
            // The word must be long enough, and each of its first letters must agree with the search word.
            if (end - start >= m) {
                int k = 0;
                while (k < m && sentence.charAt(start + k) == searchWord.charAt(k)) {
                    k++;
                }
                if (k == m) {
                    return number;
                }
            }
            number++;
            start = end + 1;
        }
        return -1;
    }
}
