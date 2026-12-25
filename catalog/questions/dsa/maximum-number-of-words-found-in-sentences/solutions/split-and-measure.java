class Solution {
    public int mostWordsFound(String[] sentences) {
        int most = 0;
        for (String sentence : sentences) {
            String[] pieces = sentence.split(" ");  // a new list, one item for each word
            int words = pieces.length;
            most = Math.max(most, words);
        }
        return most;
    }
}
