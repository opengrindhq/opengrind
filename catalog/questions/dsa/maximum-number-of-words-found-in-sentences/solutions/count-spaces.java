class Solution {
    public int mostWordsFound(String[] sentences) {
        int most = 0;
        for (String sentence : sentences) {
            int words = 1;
            for (char c : sentence.toCharArray()) {
                if (c == ' ') words++;
            }
            most = Math.max(most, words);
        }
        return most;
    }
}
