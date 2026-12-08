class Solution {
    public boolean redundantBrackets(String s) {
        Deque<Character> stack = new ArrayDeque<>();
        for (char c : s.toCharArray()) {
            if (c != ')') {
                stack.push(c);
                continue;
            }
            boolean hasOp = false;
            while (stack.peek() != '(') {
                char top = stack.pop();
                if (top == '+' || top == '-' || top == '*' || top == '/') hasOp = true;
            }
            stack.pop();
            if (!hasOp) return true;
            stack.push('x');
        }
        return false;
    }
}
