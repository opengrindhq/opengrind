class Solution {
    public int minimumBeautifulSubstrings(String s) {
        int n = s.length();
        int unreachable = n + 1;  // more pieces than any cut can have
        int answer = fewestFrom(s, 0);
        return answer < unreachable ? answer : -1;
    }

    private boolean isBeautiful(String piece) {
        if (piece.charAt(0) != '1') return false;
        long value = Long.parseLong(piece, 2);
        while (value % 5 == 0) value /= 5;
        return value == 1;
    }

    // Fewest beautiful pieces for s from `start` on, trying every one that could come first.
    private int fewestFrom(String s, int start) {
        int n = s.length();
        int unreachable = n + 1;
        if (start == n) return 0;
        int best = unreachable;
        for (int end = start + 1; end <= n; end++) {
            String piece = s.substring(start, end);
            if (isBeautiful(piece)) {
                int rest = fewestFrom(s, end);
                int count = rest + 1;
                best = Math.min(best, count);
            }
        }
        return best;
    }
}
