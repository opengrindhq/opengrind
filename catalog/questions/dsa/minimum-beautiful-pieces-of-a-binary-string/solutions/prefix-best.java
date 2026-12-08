class Solution {
    private boolean isBeautiful(String piece) {
        if (piece.charAt(0) != '1') return false;
        long value = Long.parseLong(piece, 2);
        while (value % 5 == 0) value /= 5;
        return value == 1;
    }

    public int minimumBeautifulSubstrings(String s) {
        int n = s.length();
        int unreachable = n + 1;
        int[] best = new int[n + 1];
        Arrays.fill(best, unreachable);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                if (best[start] < unreachable && isBeautiful(s.substring(start, end)))
                    best[end] = Math.min(best[end], best[start] + 1);
            }
        }
        return best[n] < unreachable ? best[n] : -1;
    }
}
