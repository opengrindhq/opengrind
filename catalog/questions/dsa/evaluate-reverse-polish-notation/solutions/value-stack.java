class Solution {
    public int evalRPN(String[] tokens) {
        Deque<Integer> values = new ArrayDeque<>(); // finished values still waiting for an operator
        for (String token : tokens) {
            if (token.equals("+") || token.equals("-") || token.equals("*") || token.equals("/")) {
                int right = values.pop(); // finished last, so it is on top
                int left = values.pop();
                int result;
                switch (token) {
                    case "+": result = left + right; break;
                    case "-": result = left - right; break;
                    case "*": result = left * right; break;
                    default: result = left / right; // Java division truncates toward zero
                }
                values.push(result);
            } else {
                values.push(Integer.parseInt(token));
            }
        }
        return values.peek();
    }
}
