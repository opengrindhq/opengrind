class Solution {
    public long leastDamage(int power, int[] damage, int[] health) {
        int n = damage.length;
        final long[] attacks = new long[n];
        for (int i = 0; i < n; i++) {
            attacks[i] = (health[i] + power - 1) / power;
        }
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Long.compare(attacks[a] * damage[b], attacks[b] * damage[a]));
        long elapsed = 0, total = 0;
        for (int i : order) {
            elapsed += attacks[i];
            total += (long) damage[i] * elapsed;
        }
        return total;
    }
}
