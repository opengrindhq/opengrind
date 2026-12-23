class Solution {
    public boolean validPalindrome(String s) {
        int left = 0, right = s.length() - 1;
        while (left < right) {
            char first = s.charAt(left), last = s.charAt(right);
            if (first != last) {
                // Only removing one of these two letters can help: drop the left one, or the right one.
                return readsSame(s, left + 1, right) || readsSame(s, left, right - 1);
            }
            left++;
            right--;
        }
        return true;
    }

    private boolean readsSame(String s, int lo, int hi) {
        while (lo < hi) {
            char a = s.charAt(lo), b = s.charAt(hi);
            if (a != b) {
                return false;  // the one removal is already used
            }
            lo++;
            hi--;
        }
        return true;
    }
}
