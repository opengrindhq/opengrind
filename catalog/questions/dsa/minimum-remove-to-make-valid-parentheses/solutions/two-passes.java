class Solution {
    public String minRemoveToMakeValid(String s) {
        boolean[] drop = new boolean[s.length()];
        int balance = 0;  // open brackets seen and not yet closed
        // Left to right: a closing bracket that finds none waiting has no partner, so drop it.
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
        int extra = balance;  // opening brackets that are too many
        // Right to left: drop that many, rightmost first.
        for (int i = s.length() - 1; i >= 0 && extra > 0; i--) {
            if (s.charAt(i) == '(') {
                drop[i] = true;
                extra--;
            }
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            if (!drop[i]) out.append(s.charAt(i));
        }
        return out.toString();
    }
}
