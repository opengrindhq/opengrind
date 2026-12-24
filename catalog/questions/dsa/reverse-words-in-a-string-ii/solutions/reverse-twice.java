class Solution {
    public void reverseWords(char[] s) {
        int n = s.length;
        reverse(s, 0, n - 1);
        int start = 0;
        for (int i = 0; i <= n; i++) {
            if (i == n || s[i] == ' ') {
                int first = start, last = i - 1;
                reverse(s, first, last);
                start = i + 1;
            }
        }
    }

    private static void reverse(char[] s, int first, int last) {
        int lo = first, hi = last;
        while (lo < hi) {
            char tmp = s[lo];
            s[lo] = s[hi];
            s[hi] = tmp;
            lo++;
            hi--;
        }
    }
}
