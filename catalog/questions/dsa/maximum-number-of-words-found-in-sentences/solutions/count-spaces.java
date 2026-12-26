class Solution {
    public int mostWordsFound(String[] sentences) {
        int most = 0;
        for (String sentence : sentences) {
            int spaces = 0;
            for (int i = 0; i < sentence.length(); i++) {
                if (sentence.charAt(i) == ' ') spaces++;
            }
            int words = spaces + 1;  // the first word has no space before it
            most = Math.max(most, words);
        }
        return most;
    }
}
