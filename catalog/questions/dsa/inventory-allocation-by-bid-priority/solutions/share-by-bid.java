class Solution {
    public int[] allocateUnfilled(int[] bids, int[] requests, int stock) {
        int n = bids.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(bids[b], bids[a]));
        List<Integer> unfilled = new ArrayList<>();
        int start = 0;
        while (start < n) {
            int end = start;
            while (end < n && bids[order[end]] == bids[order[start]]) end++;
            int[] group = new int[end - start];
            for (int k = start; k < end; k++) group[k - start] = order[k];
            Arrays.sort(group);
            long demand = 0;
            int maxReq = 0;
            for (int i : group) {
                demand += requests[i];
                maxReq = Math.max(maxReq, requests[i]);
            }
            if (stock >= demand) {
                stock -= (int) demand;
            } else {
                // Find the most full rounds the stock can pay for.
                int lo = 0, hi = maxReq;
                while (lo < hi) {
                    int mid = (lo + hi + 1) / 2;
                    long needed = unitsFor(group, requests, mid);
                    if (needed <= stock) lo = mid; else hi = mid - 1;
                }
                int rounds = lo;
                // The next round can't finish: its units go to the first customers still waiting.
                long extra = stock - unitsFor(group, requests, rounds);
                for (int i : group) {
                    int got = Math.min(requests[i], rounds);
                    if (requests[i] > rounds && extra > 0) {
                        got++;
                        extra--;
                    }
                    if (got < requests[i]) unfilled.add(i);
                }
                stock = 0;
            }
            start = end;
        }
        Collections.sort(unfilled);
        int[] result = new int[unfilled.size()];
        for (int k = 0; k < result.length; k++) result[k] = unfilled.get(k);
        return result;
    }

    private long unitsFor(int[] group, int[] requests, int rounds) {
        long s = 0;
        for (int i : group) s += Math.min(requests[i], rounds);
        return s;
    }
}
