class Solution {
    private char[] smallestFromEach(String s) {
        int n = s.length();
        char[] smallest = new char[n + 1];
        smallest[n] = '{';  // sorts after every lowercase letter
        for (int j = n - 1; j >= 0; j--) {
            char later = smallest[j + 1];
            smallest[j] = (char) Math.min(s.charAt(j), later);
        }
        return smallest;
    }

    public String robotWithString(String s) {
        int n = s.length();
        char[] suffixMin = smallestFromEach(s);
        Deque<Character> holding = new ArrayDeque<>();
        StringBuilder paper = new StringBuilder();
        for (int i = 0; i < n; i++) {
            char letter = s.charAt(i);
            char smallestLeft = suffixMin[i + 1];  // the smallest letter still to come
            holding.push(letter);
            while (!holding.isEmpty() && holding.peek() <= smallestLeft) {
                paper.append(holding.pop());
            }
        }
        return paper.toString();
    }
}
