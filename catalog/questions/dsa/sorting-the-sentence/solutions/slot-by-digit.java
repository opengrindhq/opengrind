class Solution {
    public String sortSentence(String s) {
        String[] words = s.split(" ");
        String[] slots = new String[words.length];
        for (String word : words) {
            int position = word.charAt(word.length() - 1) - '1';
            slots[position] = word.substring(0, word.length() - 1);
        }
        return String.join(" ", slots);
    }
}
