class Solution {
    public int minInsertions(String s) {
        String text = s;
        int added = 0;
        while (true) {
            // Find the first place the text breaks the rule, fix it, and scan again from the start.
            int n = text.length();
            int opens = 0;
            int i = 0;
            int pos = -1;
            char ch = ' ';
            while (i < n) {
                if (text.charAt(i) == '(') {
                    opens++;
                    i++;
                } else if (i + 1 < n && text.charAt(i + 1) == ')') {
                    if (opens == 0) {
                        pos = i;
                        ch = '(';
                        break;
                    }
                    opens--;
                    i += 2;
                } else {
                    pos = i + 1;
                    ch = ')';
                    break;
                }
            }
            if (pos == -1) return added + 2 * opens;
            text = text.substring(0, pos) + ch + text.substring(pos);
            added++;
        }
    }
}
