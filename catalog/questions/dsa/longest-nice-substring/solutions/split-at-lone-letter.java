class Solution {
    public String longestNiceSubstring(String s) {
        boolean[] present = new boolean[128];
        for (int i = 0; i < s.length(); i++) present[s.charAt(i)] = true;
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            char other = Character.isLowerCase(c) ? Character.toUpperCase(c) : Character.toLowerCase(c);
            if (!present[other]) {
                String left = longestNiceSubstring(s.substring(0, i));
                String right = longestNiceSubstring(s.substring(i + 1));
                return right.length() > left.length() ? right : left;
            }
        }
        return s;
    }
}
