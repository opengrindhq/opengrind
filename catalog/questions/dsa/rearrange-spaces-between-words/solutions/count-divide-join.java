class Solution {
    public String reorderSpaces(String text) {
        String[] words = text.trim().split("\\s+");
        int spaces = 0;
        for (char c : text.toCharArray()) {
            if (c == ' ') spaces++;
        }
        // One word has no gaps, so every space is a leftover.
        if (words.length == 1) return words[0] + " ".repeat(spaces);
        int gaps = words.length - 1;
        int each = spaces / gaps;
        int leftover = spaces % gaps;
        StringBuilder line = new StringBuilder(words[0]);
        for (int i = 1; i < words.length; i++) {
            line.append(" ".repeat(each)).append(words[i]);
        }
        line.append(" ".repeat(leftover));
        return line.toString();
    }
}
