class Solution {
    public int evalRPN(String[] tokens) {
        Deque<Integer> values = new ArrayDeque<>();
        for (String t : tokens) {
            if (t.equals("+") || t.equals("-") || t.equals("*") || t.equals("/")) {
                int b = values.pop();
                int a = values.pop();
                switch (t) {
                    case "+": values.push(a + b); break;
                    case "-": values.push(a - b); break;
                    case "*": values.push(a * b); break;
                    default: values.push(a / b); // Java division truncates toward zero
                }
            } else {
                values.push(Integer.parseInt(t));
            }
        }
        return values.peek();
    }
}
