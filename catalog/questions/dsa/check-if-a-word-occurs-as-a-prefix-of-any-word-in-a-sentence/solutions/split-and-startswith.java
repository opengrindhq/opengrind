class Solution {
    public int isPrefixOfWord(String sentence, String searchWord) {
        String[] words = sentence.split(" ");
        for (int number = 1; number <= words.length; number++) {
            String word = words[number - 1];
            if (word.startsWith(searchWord)) {
                return number;
            }
        }
        return -1;
    }
}
