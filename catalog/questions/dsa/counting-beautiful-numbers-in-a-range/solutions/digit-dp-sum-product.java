class Solution {
    public int beautifulNumbers(int l, int r) {
        return (int) (countUpto(r) - countUpto(l - 1));
    }

    private static long countUpto(long x) {
        String digits = Long.toString(x);
        // A key packs the product and the sum as product * 100 + sum; the sum is at most 81.
        HashMap<Long, Long> freeCounts = new HashMap<>();
        long ts = 0, tp = 1;
        for (int i = 0; i < digits.length(); i++) {
            int bound = digits.charAt(i) - '0';
            HashMap<Long, Long> nxt = new HashMap<>();
            for (Map.Entry<Long, Long> entry : freeCounts.entrySet()) {
                long s = entry.getKey() % 100, p = entry.getKey() / 100;
                for (int d = 0; d < 10; d++) {
                    long key = (s == 0 && d == 0) ? 100 : (p * d) * 100 + (s + d);
                    nxt.merge(key, entry.getValue(), Long::sum);
                }
            }
            for (int d = 0; d < bound; d++) {
                long key = (ts == 0 && d == 0) ? 100 : (tp * d) * 100 + (ts + d);
                nxt.merge(key, 1L, Long::sum);
            }
            if (ts != 0 || bound != 0) {
                ts += bound;
                tp *= bound;
            }
            freeCounts = nxt;
        }
        long total = (ts > 0 && tp % ts == 0) ? 1 : 0;
        for (Map.Entry<Long, Long> entry : freeCounts.entrySet()) {
            long s = entry.getKey() % 100, p = entry.getKey() / 100;
            if (s > 0 && p % s == 0) total += entry.getValue();
        }
        return total;
    }
}
