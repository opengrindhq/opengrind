class Solution {
    public int[] restoreArray(int[][] adjacentPairs) {
        int n = adjacentPairs.length + 1;
        Set<Integer> values = new HashSet<>();
        for (int[] pair : adjacentPairs) {
            values.add(pair[0]);
            values.add(pair[1]);
        }

        // An end of the row appears in exactly one pair. Count each value by scanning all the pairs.
        int cur = Integer.MAX_VALUE;
        for (int v : values) {
            int count = 0;
            for (int[] pair : adjacentPairs) {
                if (pair[0] == v || pair[1] == v) count++;
            }
            if (count == 1) cur = Math.min(cur, v);
        }

        int[] result = new int[n];
        result[0] = cur;
        int prev = Integer.MIN_VALUE;  // no real value is this small
        for (int i = 1; i < n; i++) {
            // Find the next neighbour by scanning all the pairs again.
            int nxt = cur;
            for (int[] pair : adjacentPairs) {
                int a = pair[0], b = pair[1];
                if (cur == a && b != prev) {
                    nxt = b;
                    break;
                }
                if (cur == b && a != prev) {
                    nxt = a;
                    break;
                }
            }
            result[i] = nxt;
            prev = cur;
            cur = nxt;
        }
        return result;
    }
}
