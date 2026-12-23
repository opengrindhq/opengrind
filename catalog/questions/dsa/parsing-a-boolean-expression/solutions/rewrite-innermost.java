class Solution {
    public boolean parseBoolExpr(String expression) {
        String s = expression;
        while (s.length() > 1) {
            StringBuilder finished = new StringBuilder();
            int start = -1;  // the latest operator, while its group could still be an innermost one
            int copied = 0;  // everything before here is already in finished
            for (int i = 0; i < s.length(); i++) {
                char ch = s.charAt(i);
                if (ch == '&' || ch == '|' || ch == '!') {
                    start = i;
                } else if (ch == ')' && start >= 0) {
                    // No operator stands between start and this bracket, so this is an innermost group.
                    finished.append(s, copied, start);
                    finished.append(value(s.substring(start, i + 1)));
                    copied = i + 1;
                    start = -1;
                }
            }
            finished.append(s, copied, s.length());
            s = finished.toString();
        }
        return s.equals("t");
    }

    // The letter for a group whose arguments are only t, f and commas.
    private char value(String group) {
        char op = group.charAt(0);
        boolean result = op == '&';
        for (char c : group.toCharArray()) {
            if (c != 't' && c != 'f') {
                continue;
            }
            boolean v = c == 't';
            if (op == '!') {
                result = !v;
            } else if (op == '&') {
                result = result && v;
            } else {
                result = result || v;
            }
        }
        return result ? 't' : 'f';
    }
}
