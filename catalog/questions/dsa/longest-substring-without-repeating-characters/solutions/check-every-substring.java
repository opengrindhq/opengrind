class Solution {
    public int lengthOfLongestSubstring(String s) {
        int best = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                String piece = s.substring(start, end);
                java.util.Set<Character> letters = new java.util.HashSet<>();
                for (char ch : piece.toCharArray()) {
                    letters.add(ch);
                }
                if (letters.size() == piece.length()) {
                    best = Math.max(best, piece.length());
                }
            }
        }
        return best;
    }
}
