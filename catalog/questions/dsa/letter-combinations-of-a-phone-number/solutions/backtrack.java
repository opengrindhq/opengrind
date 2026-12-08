class Solution {
    private static final String[] KEYPAD = {"", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};

    public List<String> letterCombinations(String digits) {
        List<String> words = new ArrayList<>();
        if (digits.isEmpty()) return words;
        choose(digits, 0, new StringBuilder(), words);
        return words;
    }

    private void choose(String digits, int position, StringBuilder word, List<String> words) {
        if (position == digits.length()) {
            words.add(word.toString());
            return;
        }
        for (char letter : KEYPAD[digits.charAt(position) - '0'].toCharArray()) {
            word.append(letter);
            choose(digits, position + 1, word, words);
            word.deleteCharAt(word.length() - 1);
        }
    }
}
