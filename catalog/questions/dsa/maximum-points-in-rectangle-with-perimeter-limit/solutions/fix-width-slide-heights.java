class Solution {
    public int maxPoints(int[] xs, int[] ys, int perimeter) {
        int half = perimeter / 2; // width + height may use this much
        int n = xs.length;
        int[][] points = new int[n][];
        for (int k = 0; k < n; k++) points[k] = new int[] {xs[k], ys[k]};
        Arrays.sort(points, (a, b) -> Integer.compare(a[1], b[1])); // lowest point first
        int[] columns = Arrays.stream(xs).distinct().sorted().toArray();
        int best = 0;
        for (int i = 0; i < columns.length; i++) {
            int left = columns[i];
            for (int j = i; j < columns.length; j++) {
                int right = columns[j];
                int width = right - left;
                int room = half - width; // what is left for the height
                if (room < 0) break;     // sides further right are wider still
                int[] band = new int[n];
                int size = 0;
                for (int[] p : points) {
                    if (left <= p[0] && p[0] <= right) band[size++] = p[1];
                }
                int low = 0;
                for (int high = 0; high < size; high++) {
                    while (band[high] - band[low] > room) low++;
                    int count = high - low + 1;
                    best = Math.max(best, count);
                }
            }
        }
        return best;
    }
}
