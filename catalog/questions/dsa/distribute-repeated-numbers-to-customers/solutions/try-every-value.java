class Solution {
    private java.util.Map<Integer, Integer> stock; // copies left of each value
    private int[] orders;

    public boolean canDistribute(int[] nums, int[] quantity) {
        stock = new java.util.HashMap<>();
        for (int x : nums) {
            stock.merge(x, 1, Integer::sum);
        }
        int m = quantity.length;
        int[] rising = quantity.clone();
        java.util.Arrays.sort(rising);
        orders = new int[m];
        for (int i = 0; i < m; i++) {
            orders[i] = rising[m - 1 - i];
        }
        return place(0);
    }

    private boolean place(int i) {
        if (i == orders.length) {
            return true;
        }
        java.util.Set<Integer> tried = new java.util.HashSet<>();
        for (int value : stock.keySet()) {
            int have = stock.get(value);
            // Values with the same copies left are interchangeable: try each count once.
            if (have >= orders[i] && tried.add(have)) {
                stock.put(value, have - orders[i]);
                if (place(i + 1)) {
                    return true;
                }
                stock.put(value, have);
            }
        }
        return false;
    }
}
