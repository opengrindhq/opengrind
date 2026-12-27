class Solution {
    private String[] words;
    private int[][] ov;
    private boolean[] placed;
    private String best;

    public String shortestSuperstring(String[] words) {
        int n = words.length;
        this.words = words;
        ov = new int[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) continue;
                // The longest end of words[i] that is also the start of words[j]. A full word never counts.
                String a = words[i], b = words[j];
                for (int k = Math.min(a.length(), b.length()) - 1; k > 0; k--) {
                    boolean same = a.endsWith(b.substring(0, k));
                    if (same) {
                        ov[i][j] = k;
                        break;
                    }
                }
            }
        }
        placed = new boolean[n];
        best = null;
        place(0, -1, "");
        return best;
    }

    // `count` words are placed, `last` is the one placed most recently, and they are glued into `text`.
    private void place(int count, int last, String text) {
        if (count == words.length) {
            if (best == null || text.length() < best.length()) best = text;
            return;
        }
        for (int nxt = 0; nxt < words.length; nxt++) {
            if (placed[nxt]) continue;
            placed[nxt] = true;
            int shared = last == -1 ? 0 : ov[last][nxt];
            place(count + 1, nxt, text + words[nxt].substring(shared));
            placed[nxt] = false;
        }
    }
}
