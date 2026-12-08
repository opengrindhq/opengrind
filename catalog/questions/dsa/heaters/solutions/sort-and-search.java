class Solution {
    public int findRadius(int[] houses, int[] heaters) {
        int[] sorted = heaters.clone();
        Arrays.sort(sorted);
        int radius = 0;
        for (int house : houses) {
            int lo = 0, hi = sorted.length;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (sorted[mid] < house) lo = mid + 1;
                else hi = mid;
            }
            int nearest = Integer.MAX_VALUE;
            if (lo < sorted.length) nearest = sorted[lo] - house;
            if (lo > 0) nearest = Math.min(nearest, house - sorted[lo - 1]);
            radius = Math.max(radius, nearest);
        }
        return radius;
    }
}
