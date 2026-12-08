class Solution {
    public String replaceSpaces(String text) {
        StringBuilder out = new StringBuilder();
        for (char ch : text.toCharArray()) {
            if (ch == ' ') {
                out.append("@40");
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
