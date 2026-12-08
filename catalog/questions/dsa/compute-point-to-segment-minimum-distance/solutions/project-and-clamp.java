class Solution {
    public double pointSegmentDistance(int px, int py, int ax, int ay, int bx, int by) {
        long dx = bx - ax, dy = by - ay;
        long lengthSq = dx * dx + dy * dy;
        long along = (px - ax) * dx + (py - ay) * dy;
        if (lengthSq == 0 || along <= 0) return Math.hypot(px - ax, py - ay);
        if (along >= lengthSq) return Math.hypot(px - bx, py - by);
        long cross = dx * (py - ay) - dy * (px - ax);
        return Math.abs(cross) / Math.sqrt(lengthSq);
    }
}
