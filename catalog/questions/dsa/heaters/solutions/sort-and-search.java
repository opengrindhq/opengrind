class Solution {
    public int findRadius(int[] houses, int[] heaters) {
        int[] ordered = heaters.clone();
        Arrays.sort(ordered);
        int m = ordered.length;
        int radius = 0;
        for (int house : houses) {
            // Find the first heater at or past this house. lo ends at m when there is none.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (ordered[mid] >= house) hi = mid;
                else lo = mid + 1;
            }
            // A side with no heater counts as endlessly far away.
            int leftGap = lo > 0 ? house - ordered[lo - 1] : Integer.MAX_VALUE;
            int rightGap = lo < m ? ordered[lo] - house : Integer.MAX_VALUE;
            int nearest = Math.min(leftGap, rightGap);
            radius = Math.max(radius, nearest);
        }
        return radius;
    }
}
