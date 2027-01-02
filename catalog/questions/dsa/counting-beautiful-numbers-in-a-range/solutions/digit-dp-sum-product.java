class Solution {
    public int beautifulNumbers(int l, int r) {
        long upToR = countUpto(r);
        long belowL = countUpto(l - 1);
        return (int) (upToR - belowL);
    }

    private static long countUpto(long x) {
        String digits = Long.toString(x);
        // How many starts are already below x, for each (digit sum, digit product). Sum 0 means no nonzero digit yet.
        // A key packs the product and the sum as product * 100 + sum; the sum is at most 81.
        HashMap<Long, Long> below = new HashMap<>();
        long ownSum = 0, ownProduct = 1; // the digits of x itself so far
        for (int i = 0; i < digits.length(); i++) {
            int bound = digits.charAt(i) - '0';
            // A start below x can take any next digit. The digits of x itself drop below x only with a smaller one.
            List<long[]> starts = new ArrayList<>();
            for (Map.Entry<Long, Long> entry : below.entrySet()) {
                starts.add(new long[] {entry.getKey() % 100, entry.getKey() / 100, entry.getValue(), 10});
            }
            starts.add(new long[] {ownSum, ownProduct, 1, bound});
            below = new HashMap<>();
            for (long[] start : starts) {
                long s = start[0], p = start[1], n = start[2], top = start[3];
                for (int d = 0; d < top; d++) {
                    long key = (s == 0 && d == 0) ? 100 : (p * d) * 100 + (s + d);
                    below.merge(key, n, Long::sum);
                }
            }
            if (ownSum != 0 || bound != 0) {
                ownSum += bound;
                ownProduct *= bound;
            }
        }
        long total = (ownSum > 0 && ownProduct % ownSum == 0) ? 1 : 0;
        for (Map.Entry<Long, Long> entry : below.entrySet()) {
            long s = entry.getKey() % 100, p = entry.getKey() / 100;
            if (s > 0 && p % s == 0) total += entry.getValue();
        }
        return total;
    }
}
