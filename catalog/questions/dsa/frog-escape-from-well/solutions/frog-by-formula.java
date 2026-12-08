class Solution {
    public int frogJumps(int depth, int up, int down) {
        if (depth <= up) return 1;
        long step = up - down;
        long gap = depth - up;
        long cycles = (gap + step - 1) / step;
        return (int) cycles + 1;
    }
}
