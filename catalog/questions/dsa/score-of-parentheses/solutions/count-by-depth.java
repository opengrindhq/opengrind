class Solution {
    public int scoreOfParentheses(String s) {
        int score = 0, depth = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(') {
                depth++;
            } else {
                depth--;
                if (s.charAt(i - 1) == '(') {
                    int worth = 1 << depth;  // doubled once for each pair still open around it
                    score += worth;
                }
            }
        }
        return score;
    }
}
