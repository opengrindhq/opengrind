class Solution {
    public String convertLetters(String s) {
        StringBuilder out = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (Character.isDigit(ch)) {
                out.append(ch);
            } else {
                out.append(Character.toUpperCase(ch) - 'A' + 1);
            }
        }
        return out.toString();
    }
}
