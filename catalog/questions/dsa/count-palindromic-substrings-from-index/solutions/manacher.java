class Solution {
    public int countPalindromesFrom(String s, int start, int minLen) {
        int n = s.length();
        int m = 2 * n + 1;
        char[] t = new char[m];
        Arrays.fill(t, '#');
        for (int k = 0; k < n; k++) t[2 * k + 1] = s.charAt(k);
        int[] p = new int[m];
        int c = 0, r = 0;
        for (int i = 0; i < m; i++) {
            if (i < r) p[i] = Math.min(r - i, p[2 * c - i]);
            while (i - p[i] - 1 >= 0 && i + p[i] + 1 < m && t[i - p[i] - 1] == t[i + p[i] + 1]) p[i]++;
            if (i + p[i] > r) { c = i; r = i + p[i]; }
        }
        int l = start - 1, count = 0;
        for (int right = l + minLen - 1; right < n; right++)
            if (p[l + right + 1] >= right - l + 1) count++;
        return count;
    }
}
