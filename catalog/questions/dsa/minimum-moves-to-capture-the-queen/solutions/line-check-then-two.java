class Solution {
    private boolean between(int x, int lo, int hi) {
        return Math.min(lo, hi) < x && x < Math.max(lo, hi);
    }

    public int minMovesToCaptureTheQueen(int a, int b, int c, int d, int e, int f) {
        boolean rookSeesQueen = (a == e && !(c == a && between(d, b, f))) || (b == f && !(d == b && between(c, a, e)));
        boolean bishopSeesQueen = Math.abs(c - e) == Math.abs(d - f) && !(between(a, c, e) && (a - c) * (f - d) == (b - d) * (e - c));
        return rookSeesQueen || bishopSeesQueen ? 1 : 2;
    }
}
