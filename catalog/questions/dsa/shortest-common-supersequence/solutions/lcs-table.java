class Solution {
    public String shortestCommonSupersequence(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        // shared[i][j] is the longest run str1[i:] and str2[j:] can share in order.
        int[][] shared = new int[n + 1][m + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                if (str1.charAt(i) == str2.charAt(j)) {
                    shared[i][j] = shared[i + 1][j + 1] + 1;
                } else {
                    shared[i][j] = Math.max(shared[i + 1][j], shared[i][j + 1]);
                }
            }
        }
        StringBuilder out = new StringBuilder();
        int i = 0, j = 0;
        while (i < n && j < m) {
            if (str1.charAt(i) == str2.charAt(j)) {
                out.append(str1.charAt(i));
                i++;
                j++;
            } else if (shared[i + 1][j] >= shared[i][j + 1]) {
                out.append(str1.charAt(i));
                i++;
            } else {
                out.append(str2.charAt(j));
                j++;
            }
        }
        out.append(str1.substring(i));
        out.append(str2.substring(j));
        return out.toString();
    }
}
