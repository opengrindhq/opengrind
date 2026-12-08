class Solution {
    public boolean isSelfCrossing(int[] distance) {
        int[] d = distance;
        for (int i = 3; i < d.length; i++) {
            // The new leg cuts across the leg two back.
            if (d[i] >= d[i - 2] && d[i - 1] <= d[i - 3]) return true;
            // The new leg lands exactly on the leg three back, closing a loop.
            if (i >= 4 && d[i - 1] == d[i - 3] && d[i] + d[i - 4] >= d[i - 2]) return true;
            // The new leg wraps around and crosses the leg five back.
            if (i >= 5 && d[i - 2] >= d[i - 4] && d[i - 1] <= d[i - 3] && d[i - 1] + d[i - 5] >= d[i - 3] && d[i] + d[i - 4] >= d[i - 2]) return true;
        }
        return false;
    }
}
