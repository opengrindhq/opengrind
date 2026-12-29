class Solution {
    public long countSubstrings(String s, char c) {
        long count = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            if (s.charAt(start) != c) continue;
            for (int end = start; end < n; end++) {
                if (s.charAt(end) == c) count++;
            }
        }
        return count;
    }
}
