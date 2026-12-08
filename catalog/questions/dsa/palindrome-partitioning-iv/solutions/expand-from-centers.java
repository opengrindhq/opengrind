class Solution {
    public boolean checkPartitioning(String s) {
        int n = s.length();
        boolean[] prefixOk = new boolean[n];
        boolean[] suffixOk = new boolean[n];
        for (int i = 0; i < n; i++) {
            prefixOk[i] = isPalindrome(s, 0, i);
            suffixOk[i] = isPalindrome(s, i, n - 1);
        }
        for (int center = 0; center < n; center++) {
            for (int extra = 0; extra < 2; extra++) {
                int left = center, right = center + extra;
                while (left >= 0 && right < n && s.charAt(left) == s.charAt(right)) {
                    if (left >= 1 && prefixOk[left - 1] && right + 1 < n && suffixOk[right + 1]) {
                        return true;
                    }
                    left--;
                    right++;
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
