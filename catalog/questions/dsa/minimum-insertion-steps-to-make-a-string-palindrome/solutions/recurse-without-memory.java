class Solution {
    public int minInsertions(String s) {
        return cost(s);
    }

    private int cost(String piece) {
        // An empty piece or a single letter already reads the same both ways.
        if (piece.length() <= 1) return 0;
        char first = piece.charAt(0), last = piece.charAt(piece.length() - 1);
        if (first == last) {
            // The two ends are partners, so both are dealt with for free.
            int inside = cost(piece.substring(1, piece.length() - 1));
            return inside;
        }
        // A copy of the first letter goes at the end.
        int tail = cost(piece.substring(1));
        // Or a copy of the last letter goes at the front.
        int head = cost(piece.substring(0, piece.length() - 1));
        return 1 + Math.min(tail, head);
    }
}
