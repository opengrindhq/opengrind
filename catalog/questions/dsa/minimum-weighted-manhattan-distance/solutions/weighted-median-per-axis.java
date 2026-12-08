class Solution {
    public long minTotalCost(int[] xs, int[] ys, int[] num_people) {
        return axisCost(xs, num_people) + axisCost(ys, num_people);
    }

    private long axisCost(int[] coords, int[] weights) {
        int n = coords.length;
        Integer[] order = new Integer[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            order[i] = i;
            total += weights[i];
        }
        Arrays.sort(order, (a, b) -> Integer.compare(coords[a], coords[b]));
        long running = 0;
        int best = coords[order[0]];
        for (int idx : order) {
            running += weights[idx];
            if (2 * running >= total) {
                best = coords[idx];
                break;
            }
        }
        long cost = 0;
        for (int i = 0; i < n; i++) {
            cost += (long) weights[i] * Math.abs((long) coords[i] - best);
        }
        return cost;
    }
}
