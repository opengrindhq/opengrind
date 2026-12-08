class Solution {
    public String reorderSpaces(String text) {
        String[] words = text.trim().split("\\s+");
        int spaces = 0;
        for (char c : text.toCharArray()) {
            if (c == ' ') spaces++;
        }
        int n = words.length;
        if (n == 1) return words[0] + " ".repeat(spaces);
        int gap = spaces / (n - 1);
        int leftover = spaces % (n - 1);
        return String.join(" ".repeat(gap), words) + " ".repeat(leftover);
    }
}
