class Solution {
    public int mergeStones(int[] stones, int k) {
        int n = stones.length;
        if ((n - 1) % (k - 1) != 0) return -1;
        if (n == 1) return 0;
        int cheapest = Integer.MAX_VALUE;
        for (int start = 0; start + k <= n; start++) { // the k neighbouring piles merged first
            int move = 0;
            for (int i = start; i < start + k; i++) move += stones[i];
            int[] row = new int[n - k + 1];
            for (int i = 0; i < start; i++) row[i] = stones[i];
            row[start] = move;
            for (int i = start + k; i < n; i++) row[i - k + 1] = stones[i];
            int cost = move + mergeStones(row, k);
            if (cost < cheapest) cheapest = cost;
        }
        return cheapest;
    }
}
