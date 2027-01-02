import java.util.ArrayList;
import java.util.List;

class Solution {
    public int squareFreeSubsets(int[] nums) {
        final long MOD = 1000000007L;
        final int[] PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        long[] counts = new long[31];
        for (int v : nums) {
            counts[v]++;
        }
        List<Integer> values = new ArrayList<>();
        for (int v = 2; v <= 30; v++) {
            if (counts[v] > 0) {
                values.add(v);
            }
        }
        // A prime that divides no value never needs a bit.
        List<Integer> primes = new ArrayList<>();
        for (int p : PRIMES) {
            for (int v : values) {
                if (v % p == 0) {
                    primes.add(p);
                    break;
                }
            }
        }
        long[] ways = new long[1 << primes.size()];
        ways[0] = 1;
        for (int v : values) {
            int mask = 0;
            boolean squareFree = true;
            for (int i = 0; i < primes.size(); i++) {
                int p = primes.get(i);
                if (v % (p * p) == 0) {
                    squareFree = false;
                    break;
                }
                if (v % p == 0) {
                    mask |= 1 << i;
                }
            }
            if (!squareFree) {
                continue;
            }
            // Only one copy of v can be picked, since copies share every prime; each copy is a separate choice.
            for (int used = 0; used < ways.length; used++) {
                if ((used & mask) == 0) {
                    ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
                }
            }
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % MOD;
        }
        long withOnes = total;
        for (int i = 0; i < counts[1]; i++) {
            withOnes = withOnes * 2 % MOD;
        }
        long answer = (withOnes - 1 + MOD) % MOD;
        return (int) answer;
    }
}
