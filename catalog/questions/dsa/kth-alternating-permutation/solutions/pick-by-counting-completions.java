import java.util.ArrayList;
import java.util.List;

class Solution {
    private static final long CAP = 2000000000000000L;

    public int[] kthAlternatingPermutation(int n, long k) {
        long[] fact = new long[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) {
            fact[i] = mulCap(fact[i - 1], i);
        }

        int oddsLeft = (n + 1) / 2, evensLeft = n / 2;
        long total = Math.min(CAP, arrangements(fact, oddsLeft, evensLeft, true) + arrangements(fact, oddsLeft, evensLeft, false));
        if (k > total) {
            return new int[0];
        }

        List<Integer> remaining = new ArrayList<>();
        for (int x = 1; x <= n; x++) {
            remaining.add(x);
        }
        int[] result = new int[n];
        int previous = -1;
        for (int position = 0; position < n; position++) {
            for (int idx = 0; idx < remaining.size(); idx++) {
                int x = remaining.get(idx);
                int parity = x % 2;
                if (parity == previous) {
                    continue;
                }
                // Put x here: these numbers are left, and the next one must have the other parity.
                int oddsAfter = oddsLeft - parity, evensAfter = evensLeft - (1 - parity);
                long count = arrangements(fact, oddsAfter, evensAfter, parity == 0); // ways to finish after x
                if (k <= count) {
                    result[position] = x;
                    remaining.remove(idx);
                    previous = parity;
                    if (parity == 1) {
                        oddsLeft--;
                    } else {
                        evensLeft--;
                    }
                    break;
                }
                k -= count; // pass every permutation that has x here
            }
        }
        return result;
    }

    private static long arrangements(long[] fact, int odds, int evens, boolean startOdd) {
        int length = odds + evens;
        if (length == 0) {
            return 1;
        }
        int first = startOdd ? odds : evens;
        int second = startOdd ? evens : odds;
        if (first != (length + 1) / 2 || second != length / 2) {
            return 0;
        }
        return mulCap(fact[odds], fact[evens]);
    }

    private static long mulCap(long a, long b) {
        if (a == 0 || b == 0) {
            return 0;
        }
        if (a > CAP / b) {
            return CAP;
        }
        return Math.min(CAP, a * b);
    }
}
