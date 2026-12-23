class Solution {
    private int best = Integer.MAX_VALUE;

    public int minCost(int n, int[] cuts) {
        tryOrders(n, cuts.clone(), 0);
        return best;
    }

    // Puts each cut that is left at place `at`, then fills the places after it.
    private void tryOrders(int n, int[] order, int at) {
        if (at == order.length) {
            best = Math.min(best, costOf(n, order));
            return;
        }
        for (int i = at; i < order.length; i++) {
            swap(order, at, i);
            tryOrders(n, order, at + 1);
            swap(order, at, i);
        }
    }

    private int costOf(int n, int[] order) {
        List<int[]> pieces = new ArrayList<>();
        pieces.add(new int[] {0, n});
        int total = 0;
        for (int cut : order) {
            for (int index = 0; index < pieces.size(); index++) {
                int start = pieces.get(index)[0], end = pieces.get(index)[1];
                if (start < cut && cut < end) {
                    int length = end - start;
                    total += length;
                    pieces.set(index, new int[] {start, cut});
                    pieces.add(new int[] {cut, end});
                    break;
                }
            }
        }
        return total;
    }

    private void swap(int[] order, int a, int b) {
        int held = order[a];
        order[a] = order[b];
        order[b] = held;
    }
}
