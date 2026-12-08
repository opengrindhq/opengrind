class Solution {
    public int maxPossibleScore(int[] start, int d) {
        long[] points = new long[start.length];
        for (int i = 0; i < start.length; i++) points[i] = start[i];
        Arrays.sort(points);
        int n = points.length;
        long low = 0, high = (points[n - 1] + d - points[0]) / (n - 1);
        while (low < high) {
            long gap = (low + high + 1) / 2;
            // Place each number as far left as the gap allows, and check it still lies in its range.
            long previous = points[0];
            boolean fits = true;
            for (int i = 1; i < n && fits; i++) {
                long spot = Math.max(points[i], previous + gap);
                if (spot > points[i] + d) fits = false;
                previous = spot;
            }
            if (fits) low = gap;
            else high = gap - 1;
        }
        return (int) low;
    }
}
