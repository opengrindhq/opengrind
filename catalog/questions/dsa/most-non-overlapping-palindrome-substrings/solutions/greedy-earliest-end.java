class Solution {
    public int maxPalindromes(String s, int k) {
        int n = s.length();
        // pal[a][b] is true when s[a..b] reads the same forwards and backwards.
        boolean[][] pal = new boolean[n][n];
        for (int a = n - 1; a >= 0; a--)
            for (int b = a; b < n; b++)
                if (s.charAt(a) == s.charAt(b) && (b - a < 2 || pal[a + 1][b - 1]))
                    pal[a][b] = true;

        int count = 0, last = -1;
        for (int end = 0; end < n; end++)
            for (int start = last + 1; start <= end - k + 1; start++)
                if (pal[start][end]) {
                    count++;
                    last = end;
                    break;
                }
        return count;
    }
}
