class Solution {
    public int minDeletionSize(String[] strs) {
        int m = strs[0].length();
        int[] longest = new int[m];
        Arrays.fill(longest, 1);
        for (int j = 0; j < m; j++) {
            for (int i = 0; i < j; i++) {
                boolean fits = true;
                for (String row : strs) {
                    if (row.charAt(i) > row.charAt(j)) {
                        fits = false;
                        break;
                    }
                }
                if (fits) longest[j] = Math.max(longest[j], longest[i] + 1);
            }
        }
        int most = 0;
        for (int length : longest) most = Math.max(most, length);
        return m - most;
    }
}
