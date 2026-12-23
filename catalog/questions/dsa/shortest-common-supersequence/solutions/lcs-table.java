class Solution {
    public String shortestCommonSupersequence(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        // shared[i][j] is the most letters str1[i:] and str2[j:] can share in order.
        int[][] shared = new int[n + 1][m + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                char a = str1.charAt(i), b = str2.charAt(j);
                int most;
                if (a == b) {
                    int corner = shared[i + 1][j + 1];
                    most = corner + 1;
                } else {
                    int below = shared[i + 1][j], right = shared[i][j + 1];
                    most = Math.max(below, right);
                }
                shared[i][j] = most;
            }
        }
        StringBuilder out = new StringBuilder();
        int i = 0, j = 0;
        while (i < n && j < m) {
            char a = str1.charAt(i), b = str2.charAt(j);
            if (a == b) {
                out.append(a);
                i++;
                j++;
            } else {
                int below = shared[i + 1][j], right = shared[i][j + 1];
                if (below >= right) {
                    out.append(a);
                    i++;
                } else {
                    out.append(b);
                    j++;
                }
            }
        }
        // At most one of the two words has letters left.
        String rest = str1.substring(i) + str2.substring(j);
        out.append(rest);
        return out.toString();
    }
}
