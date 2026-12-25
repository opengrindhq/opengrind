class Solution {
    public String reverseParentheses(String s) {
        ArrayDeque<StringBuilder> stack = new ArrayDeque<>();
        stack.push(new StringBuilder());
        for (char ch : s.toCharArray()) {
            if (ch == '(') {
                stack.push(new StringBuilder());
            } else if (ch == ')') {
                StringBuilder done = stack.pop();
                done.reverse();
                stack.peek().append(done);
            } else {
                stack.peek().append(ch);
            }
        }
        return stack.peek().toString();
    }
}
