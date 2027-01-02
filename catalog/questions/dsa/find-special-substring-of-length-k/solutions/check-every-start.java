class Solution {
    public boolean hasSpecialSubstring(String s, int k) {
        int n = s.length();
        for (int start = 0; start + k <= n; start++) {
            int end = start + k - 1;
            int same = 0;
            for (int i = start; i <= end; i++) {
                if (s.charAt(i) == s.charAt(start)) {
                    same++;
                }
            }
            char before = start > 0 ? s.charAt(start - 1) : ' ';
            char after = end + 1 < n ? s.charAt(end + 1) : ' ';
            if (same == k && before != s.charAt(start) && after != s.charAt(start)) {
                return true;
            }
        }
        return false;
    }
}
