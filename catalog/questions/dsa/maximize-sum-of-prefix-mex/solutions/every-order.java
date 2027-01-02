class Solution {
    private long best;

    public long maxPrefixMexSum(int[] arr) {
        best = 0;
        tryOrders(arr.clone(), 0);
        return best;
    }

    private void tryOrders(int[] order, int start) {
        if (start == order.length) {
            best = Math.max(best, sumOfMexes(order));
            return;
        }
        for (int i = start; i < order.length; i++) {
            swap(order, start, i);
            tryOrders(order, start + 1);
            swap(order, start, i);
        }
    }

    private long sumOfMexes(int[] order) {
        Set<Integer> seen = new HashSet<>();
        int mex = 0;
        long total = 0;
        for (int value : order) {
            seen.add(value);
            while (seen.contains(mex)) mex++;
            total += mex;
        }
        return total;
    }

    private void swap(int[] order, int a, int b) {
        int held = order[a];
        order[a] = order[b];
        order[b] = held;
    }
}
