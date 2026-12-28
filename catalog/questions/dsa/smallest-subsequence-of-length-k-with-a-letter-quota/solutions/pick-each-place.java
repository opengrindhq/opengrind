class Solution {
    public String smallestSubsequence(String s, int k, char letter, int repetition) {
        int n = s.length();
        int[] spots = new int[n]; // where the copies of letter stand
        int total = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == letter) spots[total++] = i;
        }
        StringBuilder picks = new StringBuilder();
        int got = 0; // copies of letter picked so far
        int start = 0; // the first position this place may use
        for (int place = 0; place < k; place++) {
            int after = k - place - 1; // places still to fill after this one
            int owed = repetition - got; // copies the quota still needs
            int room = n - after - 1; // a pick past here leaves too few characters
            int last = room;
            if (owed > 0) {
                last = Math.min(last, spots[total - owed]); // a pick past here leaves too few copies
            }
            int best = -1;
            for (int i = start; i <= last; i++) {
                if (owed > after && s.charAt(i) != letter) continue; // every place left must hold letter
                if (best == -1 || s.charAt(i) < s.charAt(best)) best = i;
            }
            picks.append(s.charAt(best));
            if (s.charAt(best) == letter) got++;
            start = best + 1;
        }
        return picks.toString();
    }
}
