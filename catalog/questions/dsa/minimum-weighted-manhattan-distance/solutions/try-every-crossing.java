class Solution {
    public long minTotalCost(int[] xs, int[] ys, int[] num_people) {
        int[] x_places = Arrays.stream(xs).distinct().sorted().toArray();
        int[] y_places = Arrays.stream(ys).distinct().sorted().toArray();
        long best = -1;
        for (int y : y_places) {
            for (int x : x_places) {
                // What standing at (x, y) costs: the part paid along x, then the part paid along y.
                long x_part = 0;
                long y_part = 0;
                for (int i = 0; i < xs.length; i++) {
                    x_part += (long) num_people[i] * Math.abs(xs[i] - x);
                    y_part += (long) num_people[i] * Math.abs(ys[i] - y);
                }
                long total = x_part + y_part;
                if (best < 0 || total < best) best = total;
            }
        }
        return best;
    }
}
