class Solution {
    public boolean backspaceCompare(String s, String t) {
        String left_s = typed(s);
        String left_t = typed(t);
        return left_s.equals(left_t);
    }

    private static String typed(String text) {
        StringBuilder out = new StringBuilder();
        for (char ch : text.toCharArray()) {
            if (ch == '#') {
                if (out.length() > 0) out.deleteCharAt(out.length() - 1);
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
