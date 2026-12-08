class Solution {
    public int longestNearMatch(String s, String t) {
        int n = s.length(), m = t.length(), best = 0;
        for (int shift = -(m - 1); shift < n; shift++) {
            int lo = Math.max(0, shift), hi = Math.min(n, m + shift);
            int left = lo, soft = -1;
            for (int i = lo; i < hi; i++) {
                char x = s.charAt(i), y = t.charAt(i - shift);
                if (x != y) {
                    if (isVowel(x) != isVowel(y)) {
                        left = i + 1;
                        soft = -1;
                        continue;
                    }
                    if (soft >= left) left = soft + 1;
                    soft = i;
                }
                best = Math.max(best, i + 1 - left);
            }
        }
        return best;
    }

    private boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }
}
