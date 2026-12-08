class Solution {
    private int rank(char op) {
        if (op == '^') return 3;
        if (op == '*' || op == '/') return 2;
        return 1;
    }

    public String toPostfix(String expression) {
        StringBuilder out = new StringBuilder();
        Deque<Character> ops = new ArrayDeque<>();
        for (char ch : expression.toCharArray()) {
            if (ch == '(') {
                ops.push(ch);
            } else if (ch == ')') {
                while (ops.peek() != '(') {
                    out.append(ops.pop());
                }
                ops.pop();
            } else if ("+-*/^".indexOf(ch) >= 0) {
                while (!ops.isEmpty() && ops.peek() != '(') {
                    int top = rank(ops.peek());
                    int now = rank(ch);
                    if (top > now || (top == now && ch != '^')) {
                        out.append(ops.pop());
                    } else {
                        break;
                    }
                }
                ops.push(ch);
            } else {
                out.append(ch);
            }
        }
        while (!ops.isEmpty()) {
            out.append(ops.pop());
        }
        return out.toString();
    }
}
