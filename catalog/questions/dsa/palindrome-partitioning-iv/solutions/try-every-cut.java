class Solution {
    public boolean checkPartitioning(String s) {
        int n = s.length();
        for (int i = 1; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Cut before i and before j.
                boolean firstOk = isPalindrome(s, 0, i - 1);
                boolean middleOk = firstOk && isPalindrome(s, i, j - 1);
                boolean allOk = middleOk && isPalindrome(s, j, n - 1);
                if (allOk) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean isPalindrome(String s, int l, int r) {
        while (l < r) {
            if (s.charAt(l++) != s.charAt(r--)) {
                return false;
            }
        }
        return true;
    }
}
