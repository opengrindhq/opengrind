class Solution {
    public String makeFancyString(String s) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            int k = out.length();
            if (k >= 2 && out.charAt(k - 1) == ch && out.charAt(k - 2) == ch) {
                continue;
            }
            out.append(ch);
        }
        return out.toString();
    }
}
