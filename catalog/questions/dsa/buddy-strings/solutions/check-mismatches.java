class Solution {
    public boolean buddyStrings(String s, String goal) {
        if (s.length() != goal.length()) return false;
        List<Integer> diff = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) != goal.charAt(i)) {
                diff.add(i);
                if (diff.size() > 2) return false;
            }
        }
        if (diff.isEmpty()) {
            boolean[] seen = new boolean[256];
            for (int k = 0; k < s.length(); k++) {
                char ch = s.charAt(k);
                if (seen[ch]) return true;
                seen[ch] = true;
            }
            return false;
        }
        if (diff.size() != 2) return false;
        int first = diff.get(0), second = diff.get(1);
        return s.charAt(first) == goal.charAt(second) && s.charAt(second) == goal.charAt(first);
    }
}
