class Solution {
    public String removeOuterParentheses(String s) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            int before = 0;
            for (int j = 0; j < i; j++) before += s.charAt(j) == '(' ? 1 : -1;
            int after = before + (c == '(' ? 1 : -1);
            if ((c == '(' && before > 0) || (c == ')' && after > 0)) out.append(c);
        }
        return out.toString();
    }
}
