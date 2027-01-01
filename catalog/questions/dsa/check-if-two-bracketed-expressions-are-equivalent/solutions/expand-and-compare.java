class Solution {
    public boolean checkEquivalent(String s1, String s2) {
        return counts(s1).equals(counts(s2));
    }

    private Map<Character, Integer> counts(String expr) {
        Map<Character, Integer> totals = new HashMap<>();
        Deque<Integer> groups = new ArrayDeque<>();
        groups.push(1);
        int pending = 1;
        for (char ch : expr.toCharArray()) {
            if (ch == '+') continue;
            if (ch == '-') {
                pending = -pending;
            } else if (ch == '(') {
                groups.push(groups.peek() * pending);
                pending = 1;
            } else if (ch == ')') {
                groups.pop();
                pending = 1;
            } else {
                int sign = groups.peek() * pending;
                totals.merge(ch, sign, Integer::sum);
                pending = 1;
            }
        }
        totals.values().removeIf(v -> v == 0);
        return totals;
    }
}
