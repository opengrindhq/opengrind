class Solution {
    public int maxBananas(int bananas, int capacity, int distance) {
        int low = 0, high = bananas;
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (reachable(mid, bananas, capacity, distance)) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }

    private boolean reachable(int count, int bananas, int capacity, int distance) {
        long need = count;
        for (int step = 0; step < distance; step++) {
            if (need == 0) {
                return true;
            }
            long trips = Math.max(1, (need - 1 + capacity - 3) / (capacity - 2));
            need += 2 * trips - 1;
            if (need > bananas) {
                return false;
            }
        }
        return need <= bananas;
    }
}
