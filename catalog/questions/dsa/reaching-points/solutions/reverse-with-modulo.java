class Solution {
    public boolean reachingPoints(int sx, int sy, int tx, int ty) {
        // Undo moves from the target. Taking the smaller coordinate away again and again is one remainder.
        while (tx > sx && ty > sy && tx != ty) {
            if (tx > ty) tx %= ty;
            else ty %= tx;
        }
        if (tx == sx && ty == sy) return true;
        // One coordinate is at its start: the other must be a whole number of steps above its start.
        if (tx == sx) {
            int gap = ty - sy;
            int leftover = gap % tx;
            return gap > 0 && leftover == 0;
        }
        if (ty == sy) {
            int gap = tx - sx;
            int leftover = gap % ty;
            return gap > 0 && leftover == 0;
        }
        return false;
    }
}
