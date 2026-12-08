class Solution {
    public int numberOfSubstrings(String s, int k) {
        int n = s.length();
        // counts[c] is how often letter c appears in the window [left, right).
        int[] counts = new int[26];
        int right = 0;
        long total = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && maxCount(counts) < k) {
                counts[s.charAt(right) - 'a']++;
                right++;
            }
            if (maxCount(counts) >= k) {
                // The window [left, right - 1] qualifies, so every substring from left ending at or after it does too.
                total += n - right + 1;
            }
            counts[s.charAt(left) - 'a']--;
        }
        return (int) total;
    }

    private int maxCount(int[] counts) {
        int best = 0;
        for (int c : counts) {
            best = Math.max(best, c);
        }
        return best;
    }
}
