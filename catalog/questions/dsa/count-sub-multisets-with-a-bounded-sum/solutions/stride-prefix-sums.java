import java.util.*;

class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countSubMultisets(int[] nums, int l, int r) {
        TreeMap<Integer, Integer> counts = new TreeMap<>();
        int total = 0;
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
            total += x;
        }
        long zeros = counts.getOrDefault(0, 0);
        counts.remove(0);
        // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
        long[] ways = new long[total + 1];
        ways[0] = 1;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            // Running sums along each chain of sums that differ by value: summed[s] adds ways[s], ways[s - value], and so on.
            long[] summed = new long[total + 1];
            for (int s = 0; s <= total; s++) {
                summed[s] = (ways[s] + (s >= value ? summed[s - value] : 0)) % MOD;
            }
            // Taking 0 to count copies covers a window of count + 1 steps, so it is a difference of two running sums.
            long step = (long) (count + 1) * value;
            long[] next = new long[total + 1];
            for (int s = 0; s <= total; s++) {
                long back = (s >= step) ? summed[(int) (s - step)] : 0;
                next[s] = ((summed[s] - back) % MOD + MOD) % MOD;
            }
            ways = next;
        }
        long answer = 0;
        for (int s = l; s <= r && s <= total; s++) {
            answer = (answer + ways[s]) % MOD;
        }
        return (int) (answer * ((zeros + 1) % MOD) % MOD);
    }
}
