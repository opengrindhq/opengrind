class Solution {
    public boolean wordPattern(String pattern, String s) {
        String[] words = s.split(" ");
        if (words.length != pattern.length()) {
            return false;
        }
        Map<Character, String> letterToWord = new HashMap<>();
        Map<String, Character> wordToLetter = new HashMap<>();
        for (int i = 0; i < words.length; i++) {
            char letter = pattern.charAt(i);
            String word = words[i];
            if (letterToWord.containsKey(letter) && !letterToWord.get(letter).equals(word)) {
                return false;
            }
            if (wordToLetter.containsKey(word) && wordToLetter.get(word).charValue() != letter) {
                return false;
            }
            letterToWord.put(letter, word);
            wordToLetter.put(word, letter);
        }
        return true;
    }
}
