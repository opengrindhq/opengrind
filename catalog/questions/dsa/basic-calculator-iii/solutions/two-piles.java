class Solution {
    public int calculate(String s) {
        Deque<Integer> nums = new ArrayDeque<>();
        Deque<Character> ops = new ArrayDeque<>();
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
        switch (op) {
            case '+': nums.push(a + b); break;
            case '-': nums.push(a - b); break;
            case '*': nums.push(a * b); break;
            default: nums.push(a / b);  // Java division truncates toward zero
        }
    }
}
