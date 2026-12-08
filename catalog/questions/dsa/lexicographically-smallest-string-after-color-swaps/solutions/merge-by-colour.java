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
        while (i < black.length() && j < white.length()) {
            if (black.charAt(i) < white.charAt(j)) out.append(black.charAt(i++));
            else out.append(white.charAt(j++));
        }
        out.append(black.substring(i));
        out.append(white.substring(j));
        return out.toString();
    }
}
