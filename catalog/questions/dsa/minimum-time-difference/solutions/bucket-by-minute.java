class Solution {
    public int findMinDifference(String[] timePoints) {
        boolean[] seen = new boolean[1440];
        for (String t : timePoints) {
            int minute = Integer.parseInt(t.substring(0, 2)) * 60 + Integer.parseInt(t.substring(3));
            if (seen[minute]) return 0;
            seen[minute] = true;
        }
        int first = -1;
        int previous = -1;
        int best = Integer.MAX_VALUE;
        for (int m = 0; m < 1440; m++) {
            if (!seen[m]) continue;
            if (first < 0) {
                first = m;
            } else {
                best = Math.min(best, m - previous);
            }
            previous = m;
        }
        return Math.min(best, first + 1440 - previous);
    }
}
