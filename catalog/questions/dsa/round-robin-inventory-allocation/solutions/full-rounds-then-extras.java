class Solution {
    public int[] unservedCustomers(int[] customer_ids, int[] quantities, int[] bids, int[] times, int inventory) {
        int n = customer_ids.length;
        long hi = 0;
        for (int q : quantities) hi = Math.max(hi, q);
        long lo = 0;
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;
            long needed = unitsNeeded(quantities, mid);
            if (needed <= inventory) lo = mid;
            else hi = mid - 1;
        }
        long[] got = new long[n];
        for (int i = 0; i < n; i++) got[i] = Math.min(quantities[i], lo);
        long left = inventory - unitsNeeded(quantities, lo);
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> bids[a] != bids[b] ? Integer.compare(bids[b], bids[a]) : Integer.compare(times[a], times[b]));
        for (int i : order) {
            if (left == 0) break;
            if (quantities[i] > lo) { got[i]++; left--; }
        }
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < n; i++) if (got[i] == 0) result.add(customer_ids[i]);
        Collections.sort(result);
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }

    private long unitsNeeded(int[] quantities, long k) {
        long sum = 0;
        for (int q : quantities) sum += Math.min(q, k);
        return sum;
    }
}
