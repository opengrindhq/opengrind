class Solution {
    public String toLowerCase(String s) {
        StringBuilder out = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (ch >= 'A' && ch <= 'Z') {
                // 'a' is 32 above 'A' in character codes.
                out.append((char) (ch + 32));
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
