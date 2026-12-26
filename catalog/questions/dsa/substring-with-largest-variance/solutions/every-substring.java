class Solution {
    public int largestVariance(String s) {
        int best = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            for (int end = start; end < n; end++) {
                counts[s.charAt(end) - 'a']++;
                // The largest gap between two letters that occur is the most of one minus the least of another.
                int most = 0;
                int least = n;
                for (int k : counts) {
                    if (k == 0) continue;
                    most = Math.max(most, k);
                    least = Math.min(least, k);
                }
                int gap = most - least;
                best = Math.max(best, gap);
            }
        }
        return best;
    }
}
