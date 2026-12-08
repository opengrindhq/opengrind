class Solution {
    public String robotWithString(String s) {
        int n = s.length();
        char[] suffixMin = new char[n + 1];
        suffixMin[n] = '{';  // sorts after every lowercase letter
        for (int i = n - 1; i >= 0; i--) suffixMin[i] = (char) Math.min(s.charAt(i), suffixMin[i + 1]);
        Deque<Character> holding = new ArrayDeque<>();
        StringBuilder paper = new StringBuilder();
        for (int i = 0; i < n; i++) {
            holding.push(s.charAt(i));
            while (!holding.isEmpty() && holding.peek() <= suffixMin[i + 1]) {
                paper.append(holding.pop());
            }
        }
        return paper.toString();
    }
}
