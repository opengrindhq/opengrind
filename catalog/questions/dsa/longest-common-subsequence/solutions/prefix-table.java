class Solution {
    public int longestCommonSubsequence(String text1, String text2) {
        int n = text2.length();
        int[] above = new int[n + 1];
        for (int i = 0; i < text1.length(); i++) {
            char a = text1.charAt(i);
            int[] row = new int[n + 1];
            for (int j = 1; j <= n; j++) {
                if (a == text2.charAt(j - 1)) {
                    row[j] = above[j - 1] + 1;
                } else if (above[j] >= row[j - 1]) {
                    row[j] = above[j];
                } else {
                    row[j] = row[j - 1];
                }
            }
            above = row;
        }
        return above[n];
    }
}
