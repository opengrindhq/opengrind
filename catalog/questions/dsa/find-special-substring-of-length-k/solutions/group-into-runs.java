class Solution {
    public boolean hasSpecialSubstring(String s, int k) {
        int n = s.length();
        int start = 0;
        for (int i = 1; i <= n; i++) {
            if (i == n || s.charAt(i) != s.charAt(start)) {
                int length = i - start;
                if (length == k) {
                    return true;
                }
                start = i;
            }
        }
        return false;
    }
}
