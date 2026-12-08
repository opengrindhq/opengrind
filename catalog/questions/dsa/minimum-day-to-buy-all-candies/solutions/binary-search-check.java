class Solution {
    public int minDayToBuyAll(int[] counts, int[] offerDays, int[] offerTypes) {
        long total = 0;
        for (int k : counts) total += k;
        long lo = 1, hi = 2 * total;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (enough(mid, counts, offerDays, offerTypes, total)) hi = mid;
            else lo = mid + 1;
        }
        return (int) lo;
    }

    private boolean enough(long day, int[] counts, int[] offerDays, int[] offerTypes, long total) {
        long need = 2 * total - day;
        if (need <= 0) return true;
        long[] best = new long[counts.length];
        for (int j = 0; j < offerDays.length; j++) {
            if (offerDays[j] <= day && offerDays[j] > best[offerTypes[j]]) best[offerTypes[j]] = offerDays[j];
        }
        List<long[]> events = new ArrayList<>();
        for (int c = 0; c < counts.length; c++) {
            if (best[c] > 0) events.add(new long[]{best[c], counts[c]});
        }
        events.sort((a, b) -> Long.compare(b[0], a[0]));
        long cur = day, pool = 0, sale = 0;
        for (long[] e : events) {
            long k = Math.min(pool, cur - e[0]);
            sale += k;
            pool -= k;
            pool += e[1];
            cur = e[0];
        }
        sale += Math.min(pool, cur);
        return sale >= need;
    }
}
