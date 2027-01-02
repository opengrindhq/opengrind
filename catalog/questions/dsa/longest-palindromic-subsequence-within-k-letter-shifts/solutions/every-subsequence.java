import java.util.*;

class Solution {
    public int longestPalindromicSubsequence(String s, int k) {
        int n = s.length();
        int best = 0;
        // Each bit of mask says whether that letter of s is kept. At least one letter always is.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            StringBuilder kept = new StringBuilder();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    picked.add(i);
                    kept.append(s.charAt(i));
                }
            }
            int length = kept.length();
            int cost = 0;
            int left = 0, right = length - 1;
            // Pair the kept letters from the outside in, and add up what each pair costs to match.
            while (left < right) {
                int gap = Math.abs(kept.charAt(left) - kept.charAt(right));
                cost += Math.min(gap, 26 - gap);
                left++;
                right--;
            }
            if (cost <= k && length > best) {
                best = length;
            }
        }
        return best;
    }
}
