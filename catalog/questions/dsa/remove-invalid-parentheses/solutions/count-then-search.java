class Solution {
    public List<String> removeInvalidParentheses(String s) {
        int extraOpen = 0, extraClose = 0;
        for (char c : s.toCharArray()) {
            if (c == '(') {
                extraOpen++;
            } else if (c == ')') {
                if (extraOpen > 0) extraOpen--;
                else extraClose++;
            }
        }
        Set<String> found = new HashSet<>();
        walk(s, 0, extraOpen, extraClose, 0, new StringBuilder(), found);
        return new ArrayList<>(found);
    }

    private void walk(String s, int i, int dropOpen, int dropClose, int depth, StringBuilder kept, Set<String> found) {
        if (i == s.length()) {
            if (dropOpen == 0 && dropClose == 0 && depth == 0) found.add(kept.toString());
            return;
        }
        char c = s.charAt(i);
        if (c != '(' && c != ')') {
            kept.append(c);
            walk(s, i + 1, dropOpen, dropClose, depth, kept, found);
            kept.deleteCharAt(kept.length() - 1);
            return;
        }
        if (c == '(' && dropOpen > 0) walk(s, i + 1, dropOpen - 1, dropClose, depth, kept, found);
        if (c == ')' && dropClose > 0) walk(s, i + 1, dropOpen, dropClose - 1, depth, kept, found);
        if (c == '(') {
            kept.append(c);
            walk(s, i + 1, dropOpen, dropClose, depth + 1, kept, found);
            kept.deleteCharAt(kept.length() - 1);
        } else if (depth > 0) {
            kept.append(c);
            walk(s, i + 1, dropOpen, dropClose, depth - 1, kept, found);
            kept.deleteCharAt(kept.length() - 1);
        }
    }
}
