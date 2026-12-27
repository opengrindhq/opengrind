class Solution {
    public int[] allocateUnfilled(int[] bids, int[] requests, int stock) {
        int n = bids.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        // Highest bid first. The sort is stable, so equal bids stay in index order.
        Arrays.sort(order, (a, b) -> Integer.compare(bids[b], bids[a]));
        int[] got = new int[n];
        int start = 0;
        while (start < n) {
            int bid = bids[order[start]];
            List<Integer> waiting = new ArrayList<>();  // the customers with this bid who still want a unit
            int end = start;
            while (end < n && bids[order[end]] == bid) {
                if (requests[order[end]] > 0) waiting.add(order[end]);
                end++;
            }
            int rounds = 0;
            while (!waiting.isEmpty() && stock > 0) {
                rounds++;
                List<Integer> still = new ArrayList<>();
                for (int i : waiting) {
                    if (stock > 0) {
                        got[i]++;
                        stock--;
                    }
                    if (got[i] < requests[i]) still.add(i);
                }
                waiting = still;
            }
            start = end;
        }
        List<Integer> unfilled = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (got[i] < requests[i]) unfilled.add(i);
        }
        int[] result = new int[unfilled.size()];
        for (int k = 0; k < result.length; k++) result[k] = unfilled.get(k);
        return result;
    }
}
