class Solution {
    public long leastDamage(int power, int[] damage, int[] health) {
        int n = damage.length;
        long[] attacks = new long[n];
        for (int i = 0; i < n; i++) {
            attacks[i] = (health[i] + power - 1) / power;  // rounded up
        }
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;
        long best = -1;
        do {
            long[] dies = new long[n];  // the second each enemy dies
            long elapsed = 0, total = 0;
            for (int i : order) {
                elapsed += attacks[i];
                dies[i] = elapsed;
                total += damage[i] * dies[i];
            }
            if (best == -1 || total < best) best = total;
        } while (nextOrder(order));
        return best;
    }

    // Changes order to the next one, as in a dictionary. Returns false after the last.
    private boolean nextOrder(int[] order) {
        int left = order.length - 2;
        while (left >= 0 && order[left] > order[left + 1]) left--;
        if (left < 0) return false;
        int right = order.length - 1;
        while (order[right] < order[left]) right--;
        swap(order, left, right);
        for (int a = left + 1, b = order.length - 1; a < b; a++, b--) swap(order, a, b);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int kept = order[a];
        order[a] = order[b];
        order[b] = kept;
    }
}
