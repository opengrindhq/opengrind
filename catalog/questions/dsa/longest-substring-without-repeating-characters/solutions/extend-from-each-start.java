class Solution {
    public int lengthOfLongestSubstring(String s) {
        int best = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            java.util.Set<Character> seen = new java.util.HashSet<>();
            int end = start;
            while (end < n && !seen.contains(s.charAt(end))) {
                seen.add(s.charAt(end));
                end++;
            }
            best = Math.max(best, end - start);
        }
        return best;
    }
}
