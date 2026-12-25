class Solution {
    private String pattern, s;
    private Map<Character, String> toPiece = new HashMap<>();
    private Set<String> used = new HashSet<>();

    private boolean go(int p, int pos) {
        if (p == pattern.length()) {
            boolean done = pos == s.length();
            return done;
        }
        char ch = pattern.charAt(p);
        if (toPiece.containsKey(ch)) {
            String piece = toPiece.get(ch);
            int end = pos + piece.length();
            boolean allowed = s.startsWith(piece, pos);
            return allowed && go(p + 1, end);
        }
        for (int end = pos + 1; end <= s.length(); end++) {
            String piece = s.substring(pos, end);
            boolean allowed = !used.contains(piece);
            if (!allowed) continue;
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
