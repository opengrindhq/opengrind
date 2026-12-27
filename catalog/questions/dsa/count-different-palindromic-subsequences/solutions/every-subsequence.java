import java.util.*;

class Solution {
    public int countPalindromicSubsequences(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        // A set keeps each palindrome once, however many ways it can be made.
        Set<String> found = new HashSet<>();
        // Each bit of mask says whether that letter of s is kept. Mask 0 keeps nothing, so start at 1.
        // The mask fits while n is below 63. A longer string would never finish anyway.
        for (long mask = 1; mask < (1L << n); mask++) {
            StringBuilder built = new StringBuilder();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) built.append(s.charAt(i));
            }
            String kept = built.toString();
            String backwards = built.reverse().toString();
            if (kept.equals(backwards)) found.add(kept);
        }
        return (int) (found.size() % MOD);
    }
}
