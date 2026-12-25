class Solution {
    public String sortSentence(String s) {
        String[] words = s.split(" ");
        String[] slots = new String[words.length];
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            int digit = word.charAt(word.length() - 1) - '0';
            int position = digit - 1; // digits count from 1, slots from 0
            String letters = word.substring(0, word.length() - 1);
            slots[position] = letters;
        }
        return String.join(" ", slots);
    }
}
