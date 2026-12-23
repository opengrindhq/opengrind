class Solution {
    public int calculate(String s) {
        Deque<Integer> nums = new ArrayDeque<>();  // numbers waiting for an operator, the newest on top
        Deque<Character> ops = new ArrayDeque<>();  // operators and open brackets still waiting, the newest on top
        int n = s.length();
        int i = 0;
        while (i < n) {
            char c = s.charAt(i);
            if (Character.isDigit(c)) {
                int v = 0;
                while (i < n && Character.isDigit(s.charAt(i))) {
                    v = v * 10 + (s.charAt(i) - '0');
                    i++;
                }
                nums.push(v);
                continue;
            }
            if (c == '(') {
                ops.push(c);
            } else if (c == ')') {
                while (ops.peek() != '(') apply(nums, ops.pop());
                ops.pop();
            } else {
                while (!ops.isEmpty() && ops.peek() != '(' && rank(ops.peek()) >= rank(c))
                    apply(nums, ops.pop());
                ops.push(c);
            }
            i++;
        }
        while (!ops.isEmpty()) apply(nums, ops.pop());
        return nums.pop();
    }

    private int rank(char op) {
        return op == '+' || op == '-' ? 1 : 2;
    }

    private void apply(Deque<Integer> nums, char op) {
        int b = nums.pop();
        int a = nums.pop();
        int value;
        switch (op) {
            case '+': value = a + b; break;
            case '-': value = a - b; break;
            case '*': value = a * b; break;
            default: value = a / b;  // Java division truncates toward zero
        }
        nums.push(value);
    }
}
