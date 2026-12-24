class Solution {
    public String longestDiverseString(int a, int b, int c) {
        Map<Character, Integer> counts = new HashMap<>(Map.of('a', a, 'b', b, 'c', c));
        StringBuilder out = new StringBuilder();
        while (true) {
            int n = out.length();
            // Two equal letters at the end block that letter for this step.
            char blocked = n >= 2 && out.charAt(n - 1) == out.charAt(n - 2) ? out.charAt(n - 1) : ' ';
            Character[] order = {'a', 'b', 'c'};
            Arrays.sort(order, (x, y) -> counts.get(y) - counts.get(x));
            char pick = ' ';
            for (char ch : order) {
                if (counts.get(ch) > 0 && ch != blocked) {
                    pick = ch; // the biggest pile that may be used
                    break;
                }
            }
            if (pick == ' ') return out.toString();
            out.append(pick);
            counts.merge(pick, -1, Integer::sum);
        }
    }
}
