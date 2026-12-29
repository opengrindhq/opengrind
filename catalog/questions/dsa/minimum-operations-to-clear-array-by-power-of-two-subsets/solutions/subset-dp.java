class Solution {
    public int minOperations(int[] nums) {
        int full = 1 << nums.length;
        long[] total = new long[full];
        boolean[] valid = new boolean[full];
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask; // the first number of the set
            int others = mask ^ low;
            long value = nums[Integer.numberOfTrailingZeros(low)];
            long square = value * value;
            total[mask] = total[others] + square;
            valid[mask] = total[mask] > 0 && (total[mask] & (total[mask] - 1)) == 0;
        }
        final int INF = 1000000000; // this set can't be cleared
        int[] best = new int[full];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask; // some group has to take the first number
            int rest = mask ^ low;
            int result = INF;
            int sub = rest;
            while (true) {
                int group = sub | low;
                int left = mask ^ group;
                if (valid[group]) {
                    int operations = best[left] + 1;
                    result = Math.min(result, operations);
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            best[mask] = result;
        }
        return best[full - 1] < INF ? best[full - 1] : -1;
    }
}
