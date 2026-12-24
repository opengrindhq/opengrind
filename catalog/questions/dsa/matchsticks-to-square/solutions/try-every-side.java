class Solution {
    public boolean makesquare(int[] matchsticks) {
        long total = 0;
        for (int m : matchsticks) {
            total += m;
        }
        if (total % 4 != 0) {
            return false;
        }
        long side = total / 4;
        long[] sides = new long[4];
        return place(matchsticks, sides, side, 0);
    }

    private boolean place(int[] matchsticks, long[] sides, long side, int i) {
        if (i == matchsticks.length) {
            for (long length : sides) {
                if (length != side) {
                    return false;
                }
            }
            return true;
        }
        for (int k = 0; k < 4; k++) {
            sides[k] += matchsticks[i];
            if (place(matchsticks, sides, side, i + 1)) {
                return true;
            }
            sides[k] -= matchsticks[i];
        }
        return false;
    }
}
