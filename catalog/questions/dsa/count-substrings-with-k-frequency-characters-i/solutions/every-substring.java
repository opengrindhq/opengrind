class Solution {
    public int numberOfSubstrings(String s, int k) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int found = 0;
            for (int end = start; end < n; end++) {
                // Count the letters of s[start..end] from scratch.
                int[] counts = new int[26];
                for (int i = start; i <= end; i++) {
                    counts[s.charAt(i) - 'a']++;
                }
                if (maxCount(counts) >= k) {
                    found++;
                }
            }
            total += found;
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
