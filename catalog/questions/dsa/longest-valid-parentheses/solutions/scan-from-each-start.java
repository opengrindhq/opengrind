class Solution {
    public int longestValidParentheses(String s) {
        int best = 0;
        int n = s.length();
        for (int i = 0; i < n; i++) {
            int balance = 0;
            int longest = 0; // the longest balanced piece that starts at i
            for (int j = i; j < n; j++) {
                balance += s.charAt(j) == '(' ? 1 : -1;
                if (balance < 0) break; // a ')' with no partner: every longer piece from i holds it too
                if (balance == 0) longest = j - i + 1;
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
