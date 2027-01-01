class Solution {
    public int minRectanglesToCoverPoints(int[][] points, int w) {
        List<int[]> remaining = new ArrayList<>(Arrays.asList(points));
        int count = 0;
        while (!remaining.isEmpty()) {
            // Read every point left to find the smallest x.
            int start = remaining.get(0)[0];
            for (int[] point : remaining) start = Math.min(start, point[0]);
            long reach = (long) start + w;
            List<int[]> covered = new ArrayList<>();
            List<int[]> kept = new ArrayList<>();
            for (int[] point : remaining) {
                if (point[0] <= reach) covered.add(point);
                else kept.add(point);
            }
            remaining = kept;
            count++;
        }
        return count;
    }
}
