class Solution {
    public int countValidThresholds(int[] complexities, int a, int b) {
        int highest = complexities[0];
        for (int value : complexities) highest = Math.max(highest, value);
        int count = 0;
        // Below 1 nothing is below the cutoff, and past the highest value nothing is at or above it.
        for (int cutoff = 1; cutoff <= highest; cutoff++) {
            int below = 0;
            for (int value : complexities) {
                if (value < cutoff) below++;
            }
            int rest = complexities.length - below;
            if (below == b && rest == a) count++;
        }
        return count;
    }
}
