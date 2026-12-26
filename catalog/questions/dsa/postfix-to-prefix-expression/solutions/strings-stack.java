class Solution {
    public String postfixToPrefix(String expr) {
        Deque<String> pieces = new ArrayDeque<>();
        for (char ch : expr.toCharArray()) {
            if (Character.isLetter(ch)) {
                pieces.push(String.valueOf(ch));
            } else {
                String right = pieces.pop();
                String left = pieces.pop();
                pieces.push(ch + left + right);
            }
        }
        return pieces.pop();
    }
}
