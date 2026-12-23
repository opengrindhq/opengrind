class Solution {
    public List<String> removeInvalidParentheses(String s) {
        List<Integer> spots = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(' || s.charAt(i) == ')') spots.add(i);
        }
        int best = s.length() + 1;
        Set<String> found = new HashSet<>();
        for (int mask = 0; mask < (1 << spots.size()); mask++) {
            Set<Integer> drop = new HashSet<>();
            for (int j = 0; j < spots.size(); j++) {
                if ((mask >> j & 1) == 1) drop.add(spots.get(j));
            }
            if (drop.size() > best) continue;
            StringBuilder kept = new StringBuilder();
            for (int i = 0; i < s.length(); i++) {
                if (!drop.contains(i)) kept.append(s.charAt(i));
            }
            int depth = 0;
            boolean valid = true;
            for (char c : kept.toString().toCharArray()) {
                if (c == '(') {
                    depth++;
                } else if (c == ')') {
                    depth--;
                    if (depth < 0) {
                        valid = false;
                        break;
                    }
                }
            }
            if (!valid || depth != 0) continue;
            if (drop.size() < best) {
                best = drop.size();
                found.clear();
            }
            found.add(kept.toString());
        }
        return new ArrayList<>(found);
    }
}
