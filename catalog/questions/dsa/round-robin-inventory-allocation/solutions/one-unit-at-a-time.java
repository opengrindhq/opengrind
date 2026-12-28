class Solution {
    public int[] unservedCustomers(int[] customer_ids, int[] quantities, int[] bids, int[] times, int inventory) {
        int n = customer_ids.length;
        // Highest bid first; equal bids go by the earlier time.
        Integer[] order = new Integer[n];
        for (int c = 0; c < n; c++) order[c] = c;
        Arrays.sort(order, (a, b) -> bids[a] != bids[b] ? Integer.compare(bids[b], bids[a]) : Integer.compare(times[a], times[b]));
        int[] got = new int[n];
        int left = inventory;
        boolean gave = true;
        // Keep going round until the stock is gone or nobody wants more.
        while (left > 0 && gave) {
            gave = false;
            for (int i : order) {
                if (left == 0) break;
                if (got[i] < quantities[i]) {
                    got[i]++;
                    left--;
                    gave = true;
                }
            }
        }
        List<Integer> unserved = new ArrayList<>();
        for (int c = 0; c < n; c++) if (got[c] == 0) unserved.add(customer_ids[c]);
        Collections.sort(unserved);
        int[] out = new int[unserved.size()];
        for (int c = 0; c < out.length; c++) out[c] = unserved.get(c);
        return out;
    }
}
