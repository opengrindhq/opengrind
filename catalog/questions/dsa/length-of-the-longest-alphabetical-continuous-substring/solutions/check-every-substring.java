class Solution {
    public int longestContinuousSubstring(String s) {
        int best = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int longest = 0; // the longest alphabetical substring that begins at start
            for (int end = start; end < n; end++) {
                String part = s.substring(start, end + 1);
                if (isAlphabetical(part)) {
                    longest = part.length();
                }
            }
            best = Math.max(best, longest);
        }
        return best;
    }

    private boolean isAlphabetical(String part) {
        for (int k = 1; k < part.length(); k++) {
            if (part.charAt(k) - part.charAt(k - 1) != 1) return false;
        }
        return true;
    }
}
