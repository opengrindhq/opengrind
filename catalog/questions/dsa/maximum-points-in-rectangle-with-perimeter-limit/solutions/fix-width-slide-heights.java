class Solution {
    public int maxPoints(int[] xs, int[] ys, int perimeter) {
        int half = perimeter / 2;
        int n = xs.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(ys[a], ys[b]));
        int[] columns = Arrays.stream(xs).distinct().sorted().toArray();
        int best = 0;
        for (int i = 0; i < columns.length; i++) {
            for (int j = i; j < columns.length; j++) {
                int room = half - (columns[j] - columns[i]);
                if (room < 0) break;
                int[] band = new int[n];
                int m = 0;
                for (int k : order) {
                    if (xs[k] >= columns[i] && xs[k] <= columns[j]) band[m++] = ys[k];
                }
                int low = 0;
                for (int high = 0; high < m; high++) {
                    while (band[high] - band[low] > room) low++;
                    best = Math.max(best, high - low + 1);
                }
            }
        }
        return best;
    }
}
