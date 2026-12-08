class Solution {
    public int minMaxLatency(int[] capacities, int[] loads) {
        int n = capacities.length;
        int[] excess = new int[n];
        int[] spare = new int[n];
        for (int i = 0; i < n; i++) {
            excess[i] = Math.max(0, loads[i] - capacities[i]);
            spare[i] = Math.max(0, capacities[i] - loads[i]);
        }
        if (!feasible(excess, spare, n - 1)) return -1;
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (feasible(excess, spare, mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private boolean feasible(int[] excess, int[] spare, int limit) {
        int n = excess.length;
        ArrayDeque<int[]> needs = new ArrayDeque<>();
        ArrayDeque<int[]> freeRoom = new ArrayDeque<>();
        for (int p = 0; p < n; p++) {
            if (!needs.isEmpty() && needs.peekFirst()[0] + limit < p) return false;
            while (!freeRoom.isEmpty() && freeRoom.peekFirst()[0] + limit < p) freeRoom.pollFirst();
            if (excess[p] > 0) {
                int left = excess[p];
                while (left > 0 && !freeRoom.isEmpty()) {
                    int[] front = freeRoom.peekFirst();
                    int take = Math.min(left, front[1]);
                    front[1] -= take;
                    left -= take;
                    if (front[1] == 0) freeRoom.pollFirst();
                }
                if (left > 0) needs.addLast(new int[]{p, left});
            }
            if (spare[p] > 0) {
                int left = spare[p];
                while (left > 0 && !needs.isEmpty()) {
                    int[] front = needs.peekFirst();
                    int take = Math.min(left, front[1]);
                    front[1] -= take;
                    left -= take;
                    if (front[1] == 0) needs.pollFirst();
                }
                if (left > 0) freeRoom.addLast(new int[]{p, left});
            }
        }
        return needs.isEmpty();
    }
}
