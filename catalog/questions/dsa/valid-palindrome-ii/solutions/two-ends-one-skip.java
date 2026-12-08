class Solution {
    public boolean validPalindrome(String s) {
        int l = 0, r = s.length() - 1;
        while (l < r && s.charAt(l) == s.charAt(r)) {
            l++;
            r--;
        }
        // One removal can only fix the first mismatch: drop the left letter or the right letter.
        return l >= r || readsSameBetween(s, l + 1, r) || readsSameBetween(s, l, r - 1);
    }

    private boolean readsSameBetween(String s, int l, int r) {
        while (l < r) {
            if (s.charAt(l) != s.charAt(r)) {
                return false;
            }
            l++;
            r--;
        }
        return true;
    }
}
