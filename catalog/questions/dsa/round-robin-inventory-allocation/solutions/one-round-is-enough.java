class Solution {
    public int[] unservedCustomers(int[] customer_ids, int[] quantities, int[] bids, int[] times, int inventory) {
        int n = customer_ids.length;
        // Highest bid first; equal bids go by the earlier time.
        Integer[] order = new Integer[n];
        for (int c = 0; c < n; c++) order[c] = c;
        Arrays.sort(order, (a, b) -> bids[a] != bids[b] ? Integer.compare(bids[b], bids[a]) : Integer.compare(times[a], times[b]));
        int left = inventory;
        List<Integer> unserved = new ArrayList<>();
        // Nobody gives a unit back, so whoever gets one in the first round is served for good.
        for (int i : order) {
            if (quantities[i] > 0 && left > 0) left--;
            else unserved.add(customer_ids[i]);
        }
        Collections.sort(unserved);
        int[] out = new int[unserved.size()];
        for (int c = 0; c < out.length; c++) out[c] = unserved.get(c);
        return out;
    }
}
