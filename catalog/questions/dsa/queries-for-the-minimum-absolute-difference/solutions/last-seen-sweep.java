class Solution {
    public int[] minDifference(int[] nums, int[][] queries) {
        int q = queries.length;
        Integer[] order = new Integer[q]; // smallest right end first
        for (int i = 0; i < q; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(queries[x][1], queries[y][1]));
        int[] last = new int[101]; // last[v]: the last index where v was read, -1 before the first
        Arrays.fill(last, -1);
        int[] answers = new int[q];
        int at = 0;
        for (int qi : order) {
            int l = queries[qi][0], r = queries[qi][1];
            while (at <= r) {
                int value = nums[at];
                last[value] = at;
                at++;
            }
            List<Integer> values = new ArrayList<>(); // each value inside the window, in order
            for (int v = 1; v <= 100; v++) {
                if (last[v] >= l) values.add(v);
            }
            int best = -1;
            for (int i = 0; i + 1 < values.size(); i++) {
                if (best == -1 || values.get(i + 1) - values.get(i) < best) {
                    int low = values.get(i), high = values.get(i + 1); // the closest pair so far
                    best = high - low;
                }
            }
            answers[qi] = best;
        }
        return answers;
    }
}
