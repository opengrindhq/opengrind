import java.util.*;

class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countSubMultisets(int[] nums, int l, int r) {
        Map<Integer, Integer> counts = new TreeMap<>();
        int total = 0;
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
            total += x;
        }
        long zeros = counts.getOrDefault(0, 0);
        counts.remove(0);
        // With no values there is one way to make 0, the empty sub-multiset, and no way to make anything else.
        long[] noValues = new long[total + 1];
        noValues[0] = 1;
        // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
        long[] ways = noValues;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            long[] before = ways;
            ways = new long[total + 1];
            for (int s = 0; s <= total; s++) {
                // Try every number of copies. The values before this one must make what is left.
                long made = 0;
                for (int copies = 0; copies <= count; copies++) {
                    int left = s - copies * value;
                    if (left < 0) {
                        break;
                    }
                    made += before[left];
                }
                made %= MOD;
                ways[s] = made;
            }
        }
        // Each zero can be in or out without changing the sum: zeros + 1 choices.
        long answer = 0;
        for (int s = l; s <= r && s <= total; s++) {
            answer = (answer + ways[s]) % MOD;
        }
        answer = answer * (zeros + 1) % MOD;
        return (int) answer;
    }
}
