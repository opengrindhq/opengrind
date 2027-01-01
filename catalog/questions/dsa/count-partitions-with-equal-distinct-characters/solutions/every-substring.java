import java.util.HashSet;
import java.util.Set;

class Solution {
    public int countPartitions(String s) {
        final int MOD = 1_000_000_007;
        int n = s.length();
        int total = 0;
        for (int d = 1; d <= 26; d++) {
            // f[i]: cuts of the first i characters where every piece has exactly d distinct characters.
            int[] f = new int[n + 1];
            f[0] = 1;
            for (int i = 1; i <= n; i++) {
                for (int j = 0; j < i; j++) {
                    // The last piece runs from j to i - 1. Count its distinct characters from scratch.
                    Set<Character> letters = new HashSet<>();
                    for (int k = j; k < i; k++) letters.add(s.charAt(k));
                    int distinct = letters.size();
                    if (distinct == d) {
                        f[i] = (f[i] + f[j]) % MOD;
                    }
                }
            }
            total = (total + f[n]) % MOD;
        }
        return total;
    }
}
