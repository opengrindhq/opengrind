class Solution {
    public String encodeString(String s) {
        int n = s.length();
        // best[i][j] is the shortest encoding of s[i..j].
        String[][] best = new String[n][n];
        for (int j = 0; j < n; j++) {
            best[j][j] = s.substring(j, j + 1);
            for (int i = j - 1; i >= 0; i--) {
                String piece = s.substring(i, j + 1);
                int size = piece.length();
                String form = piece;
                for (int k = i; k < j; k++) {
                    String join = best[i][k] + best[k + 1][j]; // cut after place k
                    if (join.length() < form.length()) form = join;
                }
                // Where the piece first shows up again in itself written twice: its shortest repeating part.
                int part = (piece + piece).indexOf(piece, 1);
                if (part < size) {
                    String repeated = (size / part) + "[" + best[i][i + part - 1] + "]";
                    if (repeated.length() < form.length()) form = repeated;
                }
                best[i][j] = form;
            }
        }
        return best[0][n - 1];
    }
}
