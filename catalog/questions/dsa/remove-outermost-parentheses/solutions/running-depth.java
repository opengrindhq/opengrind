class Solution {
    public String removeOuterParentheses(String s) {
        StringBuilder out = new StringBuilder();
        int depth = 0;
        for (char c : s.toCharArray()) {
            if (c == '(') {
                if (depth > 0) out.append(c);
                depth++;
            } else {
                depth--;
                if (depth > 0) out.append(c);
            }
        }
        return out.toString();
    }
}
