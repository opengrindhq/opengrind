class Solution {
    public String orderlyQueue(String s, int k) {
        int n = s.length();
        if (k == 1) {
            // Only the first letter may move, so n - 1 moves show every string there is.
            String best = s;
            for (int turn = 1; turn < n; turn++) {
                s = s.substring(1) + s.charAt(0);
                if (s.compareTo(best) < 0) best = s;
            }
            return best;
        }
        for (int roundNo = 1; roundNo < n; roundNo++) {
            for (int move = 1; move <= n; move++) {
                // Send the smaller of the front two, so the larger stays in front. The last move sends that one too.
                int spot = move < n && s.charAt(1) < s.charAt(0) ? 1 : 0;
                char sent = s.charAt(spot);
                s = s.substring(0, spot) + s.substring(spot + 1) + sent;
            }
        }
        return s;
    }
}
