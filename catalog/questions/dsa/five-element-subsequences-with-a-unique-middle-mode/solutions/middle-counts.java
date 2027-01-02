class Solution {
    private static long pairs(long k) {
        return k * (k - 1) / 2;
    }

    public int subsequencesWithMiddleMode(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int[] values = new int[n];
        int d = 0;
        for (int i = 0; i < n; i++) {
            if (i == 0 || sorted[i] != sorted[i - 1]) values[d++] = sorted[i];
        }
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = Arrays.binarySearch(values, 0, d, nums[i]);
        long[] total = new long[d];
        for (int v : a) total[v]++;
        long[] left = new long[d];  // how many of each value stand before position j
        long equalLeft = 0;  // pairs of equal numbers on the left side
        long equalRight = 0;  // and on the right side
        for (long c : total) equalRight += pairs(c);
        long answer = 0;
        // Fix the middle pick at position j. Two picks come from its left and two from its right.
        for (int j = 0; j < n; j++) {
            int middle = a[j];
            long after = n - 1 - j;
            long sameLeft = left[middle];
            long sameRight = total[middle] - sameLeft - 1;
            long otherLeft = j - sameLeft;
            long otherRight = after - sameRight;
            equalRight -= sameRight;  // position j has left the right side

            // Three or more copies of the middle value: the other picks can be anything.
            long three = pairs(sameLeft) * pairs(otherRight) + pairs(otherLeft) * pairs(sameRight)
                + sameLeft * otherLeft * sameRight * otherRight;
            long four = pairs(sameLeft) * sameRight * otherRight + sameLeft * otherLeft * pairs(sameRight);
            long moreCopies = three + four + pairs(sameLeft) * pairs(sameRight);

            // Exactly two copies: one value v from one side, and two different values, neither of them v, from the other.
            long twoCopies = 0;
            if (j >= 2 && after >= 2 && sameLeft + sameRight > 0) {
                // Pairs of equal numbers on each side, without the middle value.
                long otherEqualLeft = equalLeft - pairs(sameLeft);
                long otherEqualRight = equalRight - pairs(sameRight);
                long differentLeft = 0;
                long differentRight = 0;
                for (int v = 0; v < d; v++) {
                    if (v == middle) continue;
                    long onLeft = left[v];
                    long onRight = total[v] - onLeft;
                    // All pairs without v, less the equal ones.
                    differentRight += onLeft * (pairs(otherRight - onRight) - (otherEqualRight - pairs(onRight)));
                    differentLeft += onRight * (pairs(otherLeft - onLeft) - (otherEqualLeft - pairs(onLeft)));
                }
                twoCopies = sameLeft * differentRight + sameRight * differentLeft;
            }

            long count = moreCopies + twoCopies;
            answer += count;
            equalLeft += sameLeft;  // position j joins the left side
            left[middle]++;
        }
        return (int) (answer % MOD);
    }
}
