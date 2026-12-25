class Solution {
    // Writes `count` faces that add up to `remaining` at the end of `found`, or says there are none.
    private boolean fill(int count, int remaining, int[] found) {
        if (count == 0) return remaining == 0;
        for (int face = 1; face <= 6; face++) {
            found[found.length - count] = face;
            if (fill(count - 1, remaining - face, found)) return true;
        }
        return false;
    }

    public int[] missingRolls(int[] rolls, int mean, int n) {
        int known = 0;
        for (int roll : rolls) known += roll;
        int needed = mean * (rolls.length + n) - known;
        int[] found = new int[n];
        return fill(n, needed, found) ? found : new int[0];
    }
}
