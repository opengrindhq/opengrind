class Solution {
    private boolean between(int x, int lo, int hi) {
        return Math.min(lo, hi) < x && x < Math.max(lo, hi);
    }

    public int minMovesToCaptureTheQueen(int a, int b, int c, int d, int e, int f) {
        // The rook needs the queen's row or column, without the bishop on that line between them.
        boolean bishopColBetween = between(d, b, f);
        boolean rowClear = a == e && !(c == a && bishopColBetween);
        boolean bishopRowBetween = between(c, a, e);
        boolean columnClear = b == f && !(d == b && bishopRowBetween);

        // The bishop needs a diagonal of the queen: as many rows away as columns, without the rook between them.
        int rowsAway = Math.abs(c - e);
        int colsAway = Math.abs(d - f);
        boolean rookRowBetween = between(a, c, e);
        boolean rookOnDiagonal = (a - c) * (f - d) == (b - d) * (e - c);
        boolean diagonalClear = rowsAway == colsAway && !(rookOnDiagonal && rookRowBetween);

        // With no clear line, one move always opens one, and the next move captures.
        int moves = rowClear || columnClear || diagonalClear ? 1 : 2;
        return moves;
    }
}
