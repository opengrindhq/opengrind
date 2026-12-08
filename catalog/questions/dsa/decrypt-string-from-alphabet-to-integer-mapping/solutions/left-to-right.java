class Solution {
    public String freqAlphabets(String s) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < s.length()) {
            if (i + 2 < s.length() && s.charAt(i + 2) == '#') {
                int code = (s.charAt(i) - '0') * 10 + (s.charAt(i + 1) - '0');
                out.append((char) ('a' + code - 1));
                i += 3;
            } else {
                out.append((char) ('a' + (s.charAt(i) - '1')));
                i += 1;
            }
        }
        return out.toString();
    }
}
