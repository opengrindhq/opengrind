class Solution {
    public int longestSubstring(String s, int k) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int[] counts = new int[26];
            int longest = 0; // the longest valid substring that begins at start
            for (int end = start; end < s.length(); end++) {
                counts[s.charAt(end) - 'a']++;
                if (allReach(counts, k)) longest = end - start + 1;
            }
            best = Math.max(best, longest);
        }
        return best;
    }

    // A letter that is missing doesn't count against the substring.
    private boolean allReach(int[] counts, int k) {
        for (int count : counts) {
            if (count > 0 && count < k) return false;
        }
        return true;
    }
}
