class Solution {
    public String replaceDigits(String s) {
        char[] chars = s.toCharArray();
        for (int i = 1; i < chars.length; i += 2) {
            // Letters are never written over, so the letter before a digit is always the one from s.
            char letter = chars[i - 1];
            int shift = chars[i] - '0';
            char moved = (char) (letter + shift);
            chars[i] = moved;
        }
        return new String(chars);
    }
}
