class Solution {
    static class Node {
        String op;
        String letter;
        Node left;
        Node right;
    }

    public String prefixToInfix(String expression) {
        // Read right to left: each operator takes the top two pieces. The first one popped is its left operand.
        Deque<Node> stack = new ArrayDeque<>();
        for (int i = expression.length() - 1; i >= 0; i--) {
            char ch = expression.charAt(i);
            Node node = new Node();
            if (ch == '+' || ch == '-' || ch == '*' || ch == '/') {
                node.op = String.valueOf(ch);
                node.left = stack.pop();
                node.right = stack.pop();
            } else {
                node.letter = String.valueOf(ch);
            }
            stack.push(node);
        }
        // Write the last piece out in order. The to-write list replaces recursion, so long chains never hit the call-stack limit.
        StringBuilder out = new StringBuilder();
        Deque<Object> work = new ArrayDeque<>();
        work.push(stack.peek());
        while (!work.isEmpty()) {
            Object item = work.pop();
            if (item instanceof String) {
                out.append((String) item);
            } else {
                Node node = (Node) item;
                if (node.letter != null) {
                    out.append(node.letter);
                } else {
                    work.push(")");
                    work.push(node.right);
                    work.push(node.op);
                    work.push(node.left);
                    work.push("(");
                }
            }
        }
        return out.toString();
    }
}
