class Solution {
    public NestedInteger deserialize(String s) {
        if (s.charAt(0) != '[') return new NestedInteger(Integer.parseInt(s));
        Deque<NestedInteger> stack = new ArrayDeque<>();
        NestedInteger result = null;
        StringBuilder num = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (ch == '[') {
                stack.push(new NestedInteger());
            } else if (ch == ']' || ch == ',') {
                if (num.length() > 0) {
                    stack.peek().add(new NestedInteger(Integer.parseInt(num.toString())));
                    num.setLength(0);
                }
                if (ch == ']') {
                    NestedInteger done = stack.pop();
                    if (stack.isEmpty()) result = done;
                    else stack.peek().add(done);
                }
            } else {
                num.append(ch);
            }
        }
        return result;
    }
}
