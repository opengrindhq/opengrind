class Solution {
    public int longestValidParentheses(String s) {
        int best = 0;
        Deque<Integer> stack = new ArrayDeque<>(); // positions with no partner yet
        stack.push(-1); // the place just before the string
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(') {
                stack.push(i);
            } else {
                stack.pop();
                if (stack.isEmpty()) {
                    // This ')' has no partner, so no later piece can start before it.
                    stack.push(i);
                } else {
                    int edge = stack.peek(); // the last bracket with no partner
                    int length = i - edge;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
