class Solution {
    public String removeOccurrences(String s, String part) {
        StringBuilder out = new StringBuilder();
        int m = part.length();
        for (int i = 0; i < s.length(); i++) {
            out.append(s.charAt(i));
            int len = out.length();
            // A new copy can only end where the last character just landed, so check the top of the stack.
            if (len >= m && out.charAt(len - 1) == part.charAt(m - 1) && out.substring(len - m).equals(part)) {
                out.setLength(len - m);
            }
        }
        return out.toString();
    }
}
