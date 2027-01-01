class Solution {
    public long maxWeight(int[] pizzas) {
        int n = pizzas.length;
        int[] sorted = pizzas.clone();
        Arrays.sort(sorted);
        int[] ranked = new int[n]; // heaviest first
        for (int i = 0; i < n; i++) {
            ranked[i] = sorted[n - 1 - i];
        }
        int days = n / 4;
        int oddDays = (days + 1) / 2;
        int evenDays = days / 2;
        // best[odd][even]: the largest gain from that many odd and even days, in any order.
        long[][] best = new long[oddDays + 1][evenDays + 1];
        for (int odd = 0; odd <= oddDays; odd++) {
            for (int even = 0; even <= evenDays; even++) {
                int used = odd + 2 * even; // an odd day uses one heavy pizza, an even day two
                if (used == 0) {
                    continue;
                }
                int gain = ranked[used - 1]; // the last day gains the last heavy pizza used
                long before;
                if (odd == 0) {
                    before = best[odd][even - 1];
                } else if (even == 0) {
                    before = best[odd - 1][even];
                } else {
                    long oddLast = best[odd - 1][even];
                    long evenLast = best[odd][even - 1];
                    before = Math.max(oddLast, evenLast);
                }
                long total = before + gain;
                best[odd][even] = total;
            }
        }
        return best[oddDays][evenDays];
    }
}
