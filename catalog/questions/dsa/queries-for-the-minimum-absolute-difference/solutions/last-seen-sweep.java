class Solution {
    public int[] minDifference(int[] nums, int[][] queries) {
        int q = queries.length;
        Integer[] order = new Integer[q];
        for (int i = 0; i < q; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(queries[x][1], queries[y][1]));
        int[] last = new int[101];
        Arrays.fill(last, -1);
        int[] answers = new int[q];
        int at = 0;
        for (int qi : order) {
            int l = queries[qi][0], r = queries[qi][1];
            while (at <= r) {
                last[nums[at]] = at;
                at++;
            }
            int best = -1, prev = -1;
            for (int v = 1; v <= 100; v++) {
                if (last[v] >= l) {
                    if (prev != -1 && (best == -1 || v - prev < best)) best = v - prev;
                    prev = v;
                }
            }
            answers[qi] = best;
        }
        return answers;
    }
}
