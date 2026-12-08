class Solution {
    public boolean parseBoolExpr(String expression) {
        if (expression.length() == 1) {
            return expression.equals("t");
        }
        // Each open group keeps its operator and the values finished so far inside it.
        Deque<Character> ops = new ArrayDeque<>();
        Deque<List<Boolean>> groups = new ArrayDeque<>();
        for (char ch : expression.toCharArray()) {
            if (ch == '&' || ch == '|' || ch == '!') {
                ops.push(ch);
                groups.push(new ArrayList<>());
            } else if (ch == 't' || ch == 'f') {
                groups.peek().add(ch == 't');
            } else if (ch == ')') {
                char op = ops.pop();
                List<Boolean> values = groups.pop();
                boolean result;
                if (op == '!') {
                    result = !values.get(0);
                } else if (op == '&') {
                    result = true;
                    for (boolean v : values) {
                        result = result && v;
                    }
                } else {
                    result = false;
                    for (boolean v : values) {
                        result = result || v;
                    }
                }
                if (groups.isEmpty()) {
                    return result;
                }
                groups.peek().add(result);
            }
        }
        return false;
    }
}
