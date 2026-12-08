class Solution {
    private String pattern, s;
    private Map<Character, String> toPiece = new HashMap<>();
    private Set<String> used = new HashSet<>();

    private boolean go(int p, int pos) {
        if (p == pattern.length()) return pos == s.length();
        char ch = pattern.charAt(p);
        if (toPiece.containsKey(ch)) {
            String piece = toPiece.get(ch);
            return s.startsWith(piece, pos) && go(p + 1, pos + piece.length());
        }
        for (int end = pos + 1; end <= s.length(); end++) {
            String piece = s.substring(pos, end);
            if (used.contains(piece)) continue;
            toPiece.put(ch, piece);
            used.add(piece);
            if (go(p + 1, end)) return true;
            toPiece.remove(ch);
            used.remove(piece);
        }
        return false;
    }

    public boolean wordPatternMatch(String pattern, String s) {
        this.pattern = pattern;
        this.s = s;
        toPiece.clear();
        used.clear();
        return go(0, 0);
    }
}
