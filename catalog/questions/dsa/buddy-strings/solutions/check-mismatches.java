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
            for (char ch : s.toCharArray()) {
                if (seen[ch]) return true;
                seen[ch] = true;
            }
            return false;
        }
        if (diff.size() != 2) return false;
        int i = diff.get(0), j = diff.get(1);
        return s.charAt(i) == goal.charAt(j) && s.charAt(j) == goal.charAt(i);
    }
}
