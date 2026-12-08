class Solution {
    public String compressedString(String word) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < word.length()) {
            char letter = word.charAt(i);
            int run = 0;
            // A chunk holds at most nine letters, so a longer stretch is split across chunks.
            while (i < word.length() && word.charAt(i) == letter && run < 9) {
                i++;
                run++;
            }
            out.append(run).append(letter);
        }
        return out.toString();
    }
}
