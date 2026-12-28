class Solution {
    public boolean checkPalindromeFormation(String a, String b) {
        return canMeet(a, b) || canMeet(b, a);
    }

    // x gives the left piece and y gives the right piece.
    private boolean canMeet(String x, String y) {
        int i = 0, j = x.length() - 1;
        while (i < j) {
            char left = x.charAt(i), right = y.charAt(j);
            if (left != right) {
                // No cut may use both letters, so the middle comes whole from x or whole from y.
                return isPalindrome(x, i, j) || isPalindrome(y, i, j);
            }
            i++;
            j--;
        }
        return true;
    }

    private boolean isPalindrome(String s, int lo, int hi) {
        while (lo < hi) {
            char first = s.charAt(lo), last = s.charAt(hi);
            if (first != last) return false;
            lo++;
            hi--;
        }
        return true;
    }
}
