class Solution {
    private int best;
    private Set<String> seen;

    public int maxUniqueSplit(String s) {
        best = 0;
        seen = new HashSet<>();
        extend(s, 0, 0);
        return best;
    }

    private void extend(String s, int start, int pieces) {
        int left = s.length() - start;  // letters still to cut
        if (left == 0) {
            best = Math.max(best, pieces);
            return;
        }
        for (int end = start + 1; end <= s.length(); end++) {
            String piece = s.substring(start, end);
            if (seen.contains(piece)) continue;
            seen.add(piece);
            extend(s, end, pieces + 1);
            seen.remove(piece);
        }
    }
}
