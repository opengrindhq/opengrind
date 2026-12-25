class Solution {
    public String smallestNumber(String pattern) {
        StringBuilder out = new StringBuilder();
        Deque<Integer> held = new ArrayDeque<>();
        int n = pattern.length();
        for (int i = 0; i <= n; i++) {
            int digit = i + 1;
            held.push(digit);
            if (i == n || pattern.charAt(i) == 'I') {
                while (!held.isEmpty()) {
                    out.append(held.pop());
                }
            }
        }
        return out.toString();
    }
}
