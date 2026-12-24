class Solution {
    public String removeStars(String s) {
        StringBuilder chars = new StringBuilder(s);
        while (chars.indexOf("*") >= 0) {
            int i = chars.indexOf("*");
            // No star is left of i, so the letter just before it is still standing and is the one it cancels.
            int letter = i - 1;
            chars.delete(letter, i + 1);
        }
        return chars.toString();
    }
}
