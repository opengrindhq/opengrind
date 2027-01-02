class Solution {
    private static final int INF = 1000000000;

    public int minimumChanges(String s, int k) {
        int n = s.length();
        // prices[i][j]: fewest changes that make the piece s[i..j] a semi-palindrome.
        int[][] prices = new int[n][n];
        for (int[] line : prices) java.util.Arrays.fill(line, INF);
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                prices[i][j] = piecePrice(s.substring(i, j + 1));
            }
        }
        // best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
        int[] best = new int[n + 1];
        java.util.Arrays.fill(best, INF);
        for (int end = 1; end <= n; end++) best[end] = prices[0][end - 1];
        for (int pieces = 2; pieces <= k; pieces++) {
            int[] row = new int[n + 1];
            java.util.Arrays.fill(row, INF);
            for (int end = 2 * pieces; end <= n; end++) {
                for (int start = 2 * (pieces - 1); start < end - 1; start++) {
                    // The last piece is s[start..end-1]. The letters before it form one piece fewer.
                    int before = best[start];
                    int price = prices[start][end - 1];
                    int total = before + price;
                    row[end] = Math.min(row[end], total);
                }
            }
            best = row;
        }
        return best[n];
    }

    // Written in rows of d letters, each group is a column. Compare every row with its mirror row.
    private int changesFor(String piece, int d) {
        int rows = piece.length() / d;
        int changes = 0;
        for (int group = 0; group < d; group++) {
            for (int top = 0; top < rows / 2; top++) {
                int bottom = rows - 1 - top;
                int i = top * d + group, j = bottom * d + group;
                char upper = piece.charAt(i), lower = piece.charAt(j);
                int differ = upper != lower ? 1 : 0;
                changes += differ;
            }
        }
        return changes;
    }

    // Fewest changes that make this piece a semi-palindrome. One letter has no d to try, so it stays at INF.
    private int piecePrice(String piece) {
        int length = piece.length();
        int price = INF;
        for (int d = 1; d < length; d++) {
            if (length % d == 0) price = Math.min(price, changesFor(piece, d));
        }
        return price;
    }
}
