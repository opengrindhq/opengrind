class Solution {
    public String toPascalCase(String text) {
        StringBuilder out = new StringBuilder();
        boolean startOfWord = true;
        for (char ch : text.toCharArray()) {
            if (ch == ' ') {
                startOfWord = true;
            } else {
                out.append(startOfWord ? Character.toUpperCase(ch) : ch);
                startOfWord = false;
            }
        }
        return out.toString();
    }
}
