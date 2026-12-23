class Solution {
    public int maxDepth(String s) {
        int depth = 0, best = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch == '(') {
                depth++;
                best = Math.max(best, depth);
            } else if (ch == ')') {
                depth--;
            }
        }
        return best;
    }
}
