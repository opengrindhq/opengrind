class Solution {
    public long minTotalCost(int[] xs, int[] ys, int[] num_people) {
        int n = xs.length;
        long total = 0;
        int[][] x_pairs = new int[n][];
        int[][] y_pairs = new int[n][];
        for (int i = 0; i < n; i++) {
            total += num_people[i];
            x_pairs[i] = new int[]{xs[i], num_people[i]};
            y_pairs[i] = new int[]{ys[i], num_people[i]};
        }
        Arrays.sort(x_pairs, (a, b) -> Integer.compare(a[0], b[0]));
        Arrays.sort(y_pairs, (a, b) -> Integer.compare(a[0], b[0]));
        int best_x = middle(x_pairs, total);
        int best_y = middle(y_pairs, total);
        long cost = 0;
        for (int i = 0; i < n; i++) {
            long across = Math.abs(xs[i] - best_x);
            long down = Math.abs(ys[i] - best_y);
            long distance = across + down;
            long piece = num_people[i] * distance;
            cost += piece;
        }
        return cost;
    }

    private int middle(int[][] pairs, long total) {
        long behind = 0;
        for (int[] pair : pairs) {
            behind += pair[1];            // the weight at or before this coordinate
            long ahead = total - behind;  // the weight after it
            // One step further would cost `behind` more and save `ahead`.
            if (behind >= ahead) return pair[0];
        }
        return pairs[pairs.length - 1][0];
    }
}
