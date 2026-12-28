import java.util.ArrayList;
import java.util.List;

class Solution {
    public int sumOfPower(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long answer = 0;
        // Bit i of outer says whether position i is in the subsequence. inner is a group picked from inside it.
        for (long outer = 0; outer < (1L << n); outer++) {
            List<Long> found = new ArrayList<>(); // the groups inside outer that add up to k
            long inner = outer;
            while (inner > 0) {
                long total = 0;
                for (int i = 0; i < n; i++) {
                    if ((inner >> i & 1) == 1) total += nums[i];
                }
                if (total == k) found.add(inner);
                inner = (inner - 1) & outer; // the next group that uses only positions in outer
            }
            long power = found.size();
            answer = (answer + power) % MOD;
        }
        return (int) answer;
    }
}
