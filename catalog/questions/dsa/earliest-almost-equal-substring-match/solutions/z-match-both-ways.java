class Solution {
    public int minStartingIndex(String s, String pattern) {
        int n = s.length(), m = pattern.length();
        String reversedS = new StringBuilder(s).reverse().toString();
        String reversedPattern = new StringBuilder(pattern).reverse().toString();
        int[] fromLeft = zFunction(pattern + "#" + s);
        int[] fromRight = zFunction(reversedPattern + "#" + reversedS);
        for (int i = 0; i + m <= n; i++) {
            int matched = fromLeft[m + 1 + i];
            if (matched >= m) return i;
            int end = i + m - 1;
            if (fromRight[m + 1 + (n - 1 - end)] >= m - matched - 1) return i;
        }
        return -1;
    }

    private static int[] zFunction(String text) {
        int n = text.length();
        int[] z = new int[n];
        int left = 0, right = 0;
        for (int i = 1; i < n; i++) {
            if (i < right) z[i] = Math.min(right - i, z[i - left]);
            while (i + z[i] < n && text.charAt(z[i]) == text.charAt(i + z[i])) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        return z;
    }
}
