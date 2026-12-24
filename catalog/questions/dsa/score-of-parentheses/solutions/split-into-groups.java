class Solution {
    public int scoreOfParentheses(String s) {
        int total = 0, depth = 0, start = 0;
        for (int i = 0; i < s.length(); i++) {
            depth += s.charAt(i) == '(' ? 1 : -1;
            if (depth == 0) {  // the group that began at start ends here
                String inner = s.substring(start + 1, i);
                int worth = inner.isEmpty() ? 1 : 2 * scoreOfParentheses(inner);
                total += worth;
                start = i + 1;
            }
        }
        return total;
    }
}
