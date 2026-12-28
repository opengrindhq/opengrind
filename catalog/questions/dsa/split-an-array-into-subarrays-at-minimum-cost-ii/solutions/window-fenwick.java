class Solution {
    public long minimumCost(int[] nums, int k, int dist) {
        // Piece 1 always starts at 0. The other k - 1 starts lie in one window of dist + 1 positions,
        // so each window needs the sum of its k - 1 cheapest costs.
        int n = nums.length;
        int size = n - 1;
        int need = k - 1;
        // Positions 1 to n - 1 in cost order. Each gets a fixed place, 1 for the cheapest.
        Integer[] order = new Integer[size];
        for (int r = 0; r < size; r++) order[r] = r + 1;
        Arrays.sort(order, (x, y) -> nums[x] != nums[y] ? Integer.compare(nums[x], nums[y]) : Integer.compare(x, y));
        int[] place = new int[n];
        for (int r = 0; r < size; r++) place[order[r]] = r + 1;

        // A Fenwick tree over the places: for each block, how many of its positions are in the window, and their cost.
        int[] inside = new int[size + 1];
        long[] worth = new long[size + 1];

        int top = Integer.highestOneBit(size);  // the biggest power of two that is at most size

        for (int i = 1; i <= dist; i++) change(inside, worth, place[i], 1, nums[i]);
        long best = Long.MAX_VALUE;
        for (int left = 1; left < n - dist; left++) {
            int right = left + dist;
            if (left > 1) {
                int gone = left - 1;
                change(inside, worth, place[gone], -1, nums[gone]);
            }
            change(inside, worth, place[right], 1, nums[right]);
            // Walk down the tree to add up the cheapest `need` costs in the window.
            int pos = 0, missing = need;
            long cost = 0;
            for (int step = top; step > 0; step /= 2) {
                int nxt = pos + step;
                if (nxt <= size && inside[nxt] <= missing) {
                    pos = nxt;
                    missing -= inside[nxt];
                    cost += worth[nxt];
                }
            }
            best = Math.min(best, cost);
        }
        long total = nums[0] + best;
        return total;
    }

    private static void change(int[] inside, long[] worth, int j, int sign, long value) {
        for (; j < inside.length; j += j & -j) {
            inside[j] += sign;
            worth[j] += sign * value;
        }
    }
}
