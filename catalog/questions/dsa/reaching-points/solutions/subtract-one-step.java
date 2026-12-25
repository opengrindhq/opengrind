class Solution {
    public boolean reachingPoints(int sx, int sy, int tx, int ty) {
        // Undo one move at a time: the larger coordinate was the one just added to.
        while (tx >= sx && ty >= sy) {
            if (tx == sx && ty == sy) return true;
            if (tx == ty) return false;
            if (tx > ty) tx -= ty;
            else ty -= tx;
        }
        return false;
    }
}
