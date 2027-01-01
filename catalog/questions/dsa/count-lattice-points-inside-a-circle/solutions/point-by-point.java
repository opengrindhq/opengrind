class Solution {
    public int countLatticePoints(int[][] circles) {
        int top = 1;
        for (int[] c : circles) top = Math.max(top, Math.max(c[0], c[1]) + c[2] + 1);
        int total = 0;
        for (int px = 0; px < top; px++) {
            for (int py = 0; py < top; py++) {
                for (int[] c : circles) {
                    int x = c[0], y = c[1], r = c[2];
                    int dx = px - x;
                    int dy = py - y;
                    int dist = dx * dx + dy * dy;
                    int limit = r * r;
                    if (dist <= limit) {
                        total++;
                        break; // one circle is enough: the point counts once
                    }
                }
            }
        }
        return total;
    }
}
