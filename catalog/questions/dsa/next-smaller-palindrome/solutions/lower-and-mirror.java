class Solution {
    public String nextSmallerPalindrome(String s) {
        int n = s.length();
        char[] half = s.substring(0, (n + 1) / 2).toCharArray();
        int i = half.length - 1;
        while (half[i] == '0') {
            half[i] = '9';
            i--;
        }
        half[i]--;
        if (half[0] == '0') {
            return n == 1 ? "0" : "9".repeat(n - 1);
        }
        String lowered = new String(half);
        String tail = new StringBuilder(lowered.substring(0, n / 2)).reverse().toString();
        return lowered + tail;
    }
}
