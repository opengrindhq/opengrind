class Solution {
    public int numberOfSubstrings(String s, int k) {
        int n = s.length();
        // counts holds the copies of each letter in the window, s[left] up to s[right - 1].
        int[] counts = new int[26];
        int right = 0;
        int total = 0;
        for (int left = 0; left < n; left++) {
            int most = maxCount(counts);
            while (right < n && most < k) {
                counts[s.charAt(right) - 'a']++;
                right++;
                most = maxCount(counts);
            }
            if (most >= k) {
                // firstEnd is the first end that works, so every end from there on works too.
                int firstEnd = right - 1;
                int ends = n - firstEnd;
                total += ends;
            }
            counts[s.charAt(left) - 'a']--;
        }
        return total;
    }

    private int maxCount(int[] counts) {
        int best = 0;
        for (int c : counts) {
            best = Math.max(best, c);
        }
        return best;
    }
}
