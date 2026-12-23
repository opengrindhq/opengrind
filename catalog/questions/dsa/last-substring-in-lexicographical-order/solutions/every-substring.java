class Solution {
    public String lastSubstring(String s) {
        int n = s.length();
        String best = "";
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                String piece = s.substring(start, end);
                if (piece.compareTo(best) > 0) best = piece;
            }
        }
        return best;
    }
}
