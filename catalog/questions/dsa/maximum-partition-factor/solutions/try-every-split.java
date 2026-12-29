import java.math.BigInteger;

class Solution {
    public int maxPartitionFactor(int[] xs, int[] ys) {
        int n = xs.length;
        int best = 0;
        // 300 points make more splits than a long can count.
        BigInteger splits = BigInteger.ONE.shiftLeft(n - 1);
        // Point 0 stays in group 0: swapping the two groups' names gives the same split.
        // Bit i of the mask says which group point i + 1 is in. Mask 0 would leave group 1 empty.
        for (BigInteger mask = BigInteger.ONE; mask.compareTo(splits) < 0; mask = mask.add(BigInteger.ONE)) {
            int[] group = new int[n];
            for (int i = 0; i < n - 1; i++) {
                group[i + 1] = mask.testBit(i) ? 1 : 0;
            }
            // The closest two points that share a group.
            int factor = Integer.MAX_VALUE;
            for (int a = 0; a < n; a++) {
                for (int b = a + 1; b < n; b++) {
                    if (group[a] == group[b]) {
                        factor = Math.min(factor, Math.abs(xs[a] - xs[b]) + Math.abs(ys[a] - ys[b]));
                    }
                }
            }
            // With two points there is no such pair, and the factor is 0.
            if (factor == Integer.MAX_VALUE) factor = 0;
            best = Math.max(best, factor);
        }
        return best;
    }
}
