import java.util.*;

class Solution {
    public int longestPalindromeSubseq(String s) {
        int n = s.length();
        int best = 0;
        // Each bit of mask says whether that letter of s is kept.
        for (long mask = 0; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            StringBuilder built = new StringBuilder();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    picked.add(i);
                    built.append(s.charAt(i));
                }
            }
            String kept = built.toString();
            String backwards = built.reverse().toString();
            if (kept.equals(backwards) && kept.length() > best) {
                best = kept.length();
            }
        }
        return best;
    }
}
