class Solution {
    public int minDeletionSize(String[] strs) {
        int n = strs.length, m = strs[0].length();
        boolean[] tied = new boolean[n - 1];  // tied[i]: words i and i + 1 match on every column kept so far
        Arrays.fill(tied, true);
        int deleted = 0;
        for (int c = 0; c < m; c++) {
            boolean breaks = false;
            for (int i = 0; i + 1 < n; i++) {
                char upper = strs[i].charAt(c), lower = strs[i + 1].charAt(c);
                if (tied[i] && upper > lower) {
                    breaks = true;
                    break;
                }
            }
            if (breaks) {
                deleted++;
                continue;
            }
            for (int i = 0; i + 1 < n; i++)
                if (strs[i].charAt(c) < strs[i + 1].charAt(c)) tied[i] = false;
        }
        return deleted;
    }
}
