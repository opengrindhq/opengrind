class Solution {
    public String smallestAfterColorSwaps(String s, String colors) {
        StringBuilder black = new StringBuilder();
        StringBuilder white = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (colors.charAt(c - 'a') == 'B') black.append(c);
            else white.append(c);
        }
        StringBuilder out = new StringBuilder();
        int i = 0, j = 0;
        while (i < black.length() || j < white.length()) {
            char letter;
            if (j == white.length() || (i < black.length() && black.charAt(i) < white.charAt(j))) {
                letter = black.charAt(i);
                i++;
            } else {
                letter = white.charAt(j);
                j++;
            }
            out.append(letter);
        }
        return out.toString();
    }
}
