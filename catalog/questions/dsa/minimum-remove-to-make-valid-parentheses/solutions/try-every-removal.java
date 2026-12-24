class Solution {
    public String minRemoveToMakeValid(String s) {
        List<Integer> brackets = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(' || s.charAt(i) == ')') brackets.add(i);
        }
        int fewest = brackets.size() + 1;  // more than there are, so the first valid string always beats it
        String best = "";
        for (long mask = 0; mask < (1L << brackets.size()); mask++) {
            Set<Integer> drop = new HashSet<>();
            for (int b = 0; b < brackets.size(); b++) {
                if ((mask >> b & 1) == 1) drop.add(brackets.get(b));
            }
            int removed = drop.size();
            if (removed >= fewest) continue;
            StringBuilder kept = new StringBuilder();
            for (int i = 0; i < s.length(); i++) {
                if (!drop.contains(i)) kept.append(s.charAt(i));
            }
            int depth = 0;
            for (int i = 0; i < kept.length(); i++) {
                char c = kept.charAt(i);
                if (c == '(') {
                    depth++;
                } else if (c == ')') {
                    depth--;
                    if (depth < 0) break;  // a closing bracket with nothing open before it
                }
            }
            if (depth == 0) {
                fewest = removed;
                best = kept.toString();
            }
        }
        return best;
    }
}
