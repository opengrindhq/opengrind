class Solution {
    public boolean canDistribute(int[] nums, int[] quantity) {
        java.util.Map<Integer, Integer> count = new java.util.HashMap<>();
        for (int x : nums) {
            count.merge(x, 1, Integer::sum);
        }
        int m = quantity.length;
        int full = 1 << m;
        int[] need = new int[full];
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;
            need[mask] = need[mask ^ low] + quantity[Integer.numberOfTrailingZeros(low)];
        }
        boolean[] served = new boolean[full];
        served[0] = true;
        for (int have : count.values()) {
            boolean[] grown = served.clone();
            for (int mask = 1; mask < full; mask++) {
                if (grown[mask]) {
                    continue;
                }
                for (int sub = mask; sub > 0; sub = (sub - 1) & mask) {
                    int rest = mask ^ sub;
                    if (need[sub] <= have && served[rest]) {
                        grown[mask] = true;
                        break;
                    }
                }
            }
            served = grown;
        }
        return served[full - 1];
    }
}
