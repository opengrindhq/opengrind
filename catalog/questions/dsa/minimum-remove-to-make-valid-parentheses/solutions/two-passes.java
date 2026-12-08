class Solution {
    public String minRemoveToMakeValid(String s) {
        boolean[] drop = new boolean[s.length()];
        int balance = 0;  // open brackets seen and not yet closed
        // Left to right: a closing bracket with no open bracket before it can never match, so it goes.
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c == '(') {
                balance++;
            } else if (c == ')') {
                if (balance == 0) {
                    drop[i] = true;
                } else {
                    balance--;
                }
            }
        }
        // Right to left: whatever opening brackets are still unmatched go, rightmost first.
        for (int i = s.length() - 1; i >= 0 && balance > 0; i--) {
            if (s.charAt(i) == '(') {
                drop[i] = true;
                balance--;
            }
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            if (!drop[i]) out.append(s.charAt(i));
        }
        return out.toString();
    }
}
