class Solution {
    public int minDeletionSize(String[] strs) {
        int m = strs[0].length();
        int[] longest = new int[m];
        Arrays.fill(longest, 1);
        for (int j = 0; j < m; j++) {
            for (int i = 0; i < j; i++) {
                boolean ok = true;
                for (String row : strs) {
                    if (row.charAt(i) > row.charAt(j)) {
                        ok = false;
                        break;
                    }
                }
                if (ok) longest[j] = Math.max(longest[j], longest[i] + 1);
            }
        }
        int best = 0;
        for (int v : longest) best = Math.max(best, v);
        return m - best;
    }
}
