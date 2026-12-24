class Solution {
    public int minimumDeleteSum(String s1, String s2) {
        int m = s1.length(), n = s2.length();
        int total = 0;
        for (int i = 0; i < m; i++) total += s1.charAt(i);
        for (int j = 0; j < n; j++) total += s2.charAt(j);
        // above[j]: the most value the first i - 1 letters of s1 and the first j letters of s2 can both keep.
        int[] above = new int[n + 1];
        int[] row = new int[n + 1];
        for (int i = 1; i <= m; i++) {
            char a = s1.charAt(i - 1);
            int value = a;
            row[0] = 0;
            for (int j = 1; j <= n; j++) {
                char b = s2.charAt(j - 1);
                int diag = above[j - 1], up = above[j], left = row[j - 1];
                if (a == b) {
                    // Keep the pair: it adds its value to the best without both letters.
                    row[j] = diag + value;
                } else {
                    // They can't be kept as a pair: leave out a (up) or leave out b (left).
                    row[j] = Math.max(up, left);
                }
            }
            int[] spare = above;
            above = row;
            row = spare;
        }
        // A kept letter is saved in both strings, so its value comes off the total twice.
        return total - 2 * above[n];
    }
}
