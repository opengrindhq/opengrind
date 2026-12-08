class Solution {
    public int[] maximizeXor(int[] nums, int[][] queries) {
        final int BITS = 30;  // every value is below 2^30
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        Integer[] order = new Integer[queries.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> queries[a][1] - queries[b][1]);
        // Children of node t are at 2t (bit 0) and 2t + 1 (bit 1); 0 means no child.
        int[] child = new int[2 * (sorted.length * BITS + 2)];
        int nodes = 1, added = 0;
        int[] answer = new int[queries.length];
        Arrays.fill(answer, -1);
        for (int qi : order) {
            int x = queries[qi][0], limit = queries[qi][1];
            while (added < sorted.length && sorted[added] <= limit) {
                int v = sorted[added++];
                int t = 1;
                for (int b = BITS - 1; b >= 0; b--) {
                    int k = 2 * t + ((v >> b) & 1);
                    if (child[k] == 0) child[k] = ++nodes;
                    t = child[k];
                }
            }
            if (added == 0) continue;
            int t = 1, best = 0;
            for (int b = BITS - 1; b >= 0; b--) {
                int want = ((x >> b) & 1) ^ 1;
                if (child[2 * t + want] != 0) {
                    best |= 1 << b;
                    t = child[2 * t + want];
                } else {
                    t = child[2 * t + (want ^ 1)];
                }
            }
            answer[qi] = best;
        }
        return answer;
    }
}
