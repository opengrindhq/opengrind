class Solution {
    public boolean isValid(String s) {
        Deque<Character> pile = new ArrayDeque<>();
        for (char c : s.toCharArray()) {
            if (c == ')' || c == ']' || c == '}') {
                char opener = c == ')' ? '(' : (c == ']' ? '[' : '{');
                if (pile.isEmpty() || pile.peek() != opener) {
                    return false;
                }
                pile.pop();
            } else {
                pile.push(c);
            }
        }
        return pile.isEmpty();
    }
}
