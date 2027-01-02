class Solution {
    private static final int INF = 1000000000;
    private String s;
    private int n;

    public int minimumChanges(String s, int k) {
        this.s = s;
        this.n = s.length();
        return fewest(0, k);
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

    // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
    private int fewest(int start, int pieces) {
        if (pieces <= 1) return piecePrice(s.substring(start));
        int best = INF;
        // Every piece takes two letters or more, so leave two for each piece still to come.
        for (int end = start + 2; end <= n - 2 * (pieces - 1); end++) {
            String piece = s.substring(start, end);
            int price = piecePrice(piece);
            int rest = fewest(end, pieces - 1);
            int total = price + rest;
            best = Math.min(best, total);
        }
        return best;
    }
}
