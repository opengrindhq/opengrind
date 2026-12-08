class Solution {
    public boolean checkPalindromeFormation(String a, String b) {
        return canMeet(a, b) || canMeet(b, a);
    }

    private boolean canMeet(String x, String y) {
        int i = 0, j = x.length() - 1;
        while (i < j && x.charAt(i) == y.charAt(j)) {
            i++;
            j--;
        }
        if (i >= j) return true;
        return isPalindrome(x, i, j) || isPalindrome(y, i, j);
    }

    private boolean isPalindrome(String s, int i, int j) {
        while (i < j) {
            if (s.charAt(i) != s.charAt(j)) return false;
            i++;
            j--;
        }
        return true;
    }
}
