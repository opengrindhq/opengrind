class Solution {
    public int minMovesToMakePalindrome(String s) {
        StringBuilder chars = new StringBuilder(s);
        int moves = 0;
        while (chars.length() > 1) {
            String c = String.valueOf(chars.charAt(0));
            int j = chars.lastIndexOf(c);
            if (j == 0) {
                // The only copy of c is at the front, so it has to go to the centre.
                moves += chars.length() / 2;
                chars.deleteCharAt(0);
            } else {
                moves += chars.length() - 1 - j;
                chars.deleteCharAt(j);
                chars.deleteCharAt(0);
            }
        }
        return moves;
    }
}
