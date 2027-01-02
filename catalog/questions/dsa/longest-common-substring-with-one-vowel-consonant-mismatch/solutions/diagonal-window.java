class Solution {
    public int longestNearMatch(String s, String t) {
        int n = s.length(), m = t.length();
        int best = 0;
        // Each shift is one way to line the strings up: s[i] faces t[i - shift].
        for (int shift = -(m - 1); shift < n; shift++) {
            int lo = Math.max(0, shift), hi = Math.min(n, m + shift);
            int left = lo;  // where the window starts in s
            int soft = -1;  // where the window's one allowed mismatch is, or -1
            for (int i = lo; i < hi; i++) {
                int j = i - shift;
                char x = s.charAt(i), y = t.charAt(j);
                if (x != y) {
                    if (isVowel(x) != isVowel(y)) {
                        left = i + 1;  // no match may hold this pair
                        soft = -1;
                    } else {
                        if (soft >= left) {
                            left = soft + 1;  // drop only the older mismatch
                        }
                        soft = i;
                    }
                }
                int length = i + 1 - left;
                best = Math.max(best, length);
            }
        }
        return best;
    }

    private boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }
}
